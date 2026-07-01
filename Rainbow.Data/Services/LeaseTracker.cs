using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using NewLife;
using NewLife.Data;
using NewLife.Log;
using XCode.DataAccessLayer;

namespace Rainbow.Services;

/// <summary>DHCP 租约历史追踪器。将设备上线记录持久化到 SQLite，记录首次/最后在线时间</summary>
/// <remarks>
/// 使用 XCode DAL 直接操作 SQLite，不依赖完整实体模型。
/// 数据表：DeviceLease（MAC、IP、主机名、首次在线、最后在线、别名、今日时长、今日流量）
/// </remarks>
public class LeaseTracker
{
    #region 属性
    private DAL _dal;
    private Boolean _initialized;
    #endregion

    #region 构造
    /// <summary>使用指定连接名初始化</summary>
    /// <param name="connName">连接字符串名称，默认 Rainbow</param>
    public LeaseTracker(String connName = "Rainbow")
    {
        _dal = DAL.Create(connName);
    }
    #endregion

    #region 初始化
    private void EnsureTable()
    {
        if (_initialized) return;

        try
        {
            var dp = _dal.Db;
            // 创建 DeviceLease 表（如果不存在）
            var sql = @"
CREATE TABLE IF NOT EXISTS DeviceLease (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MacAddress TEXT NOT NULL UNIQUE,
    IpAddress TEXT,
    HostName TEXT,
    Alias TEXT,
    FirstSeen TEXT,
    LastSeen TEXT,
    DailyOnlineSeconds INTEGER DEFAULT 0,
    DailyTrafficBytes INTEGER DEFAULT 0,
    IsBlocked INTEGER DEFAULT 0
)";
            var ds = _dal.Session.Query(sql);
            _initialized = true;
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("LeaseTracker 初始化表失败: {0}", ex.Message);
        }
    }
    #endregion

    #region CRUD
    /// <summary>记录设备上线（首次出现则创建，否则更新最后在线时间）</summary>
    /// <param name="lease">设备租约信息</param>
    public void TrackDevice(DeviceLease lease)
    {
        if (lease == null || lease.MacAddress.IsNullOrEmpty()) return;

        EnsureTable();

        try
        {
            var existing = FindByMac(lease.MacAddress);
            if (existing != null)
            {
                // 更新最后在线时间和 IP
                var sql = "UPDATE DeviceLease SET IpAddress=@Ip, LastSeen=@Now WHERE MacAddress=@Mac";
                _dal.Session.Execute(sql, CommandType.Text,
                    _dal.Db.CreateParameter("Ip", lease.IpAddress),
                    _dal.Db.CreateParameter("Now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                    _dal.Db.CreateParameter("Mac", lease.MacAddress));
            }
            else
            {
                // 首次出现，创建记录
                var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var sql = @"
INSERT INTO DeviceLease (MacAddress, IpAddress, HostName, Alias, FirstSeen, LastSeen)
VALUES (@Mac, @Ip, @Host, @Alias, @Now, @Now)";
                _dal.Session.Execute(sql, CommandType.Text,
                    _dal.Db.CreateParameter("Mac", lease.MacAddress),
                    _dal.Db.CreateParameter("Ip", lease.IpAddress),
                    _dal.Db.CreateParameter("Host", lease.HostName ?? ""),
                    _dal.Db.CreateParameter("Alias", lease.Alias ?? ""),
                    _dal.Db.CreateParameter("Now", now));
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("LeaseTracker.TrackDevice 失败: {0}", ex.Message);
        }
    }

    /// <summary>更新设备别名</summary>
    public void UpdateAlias(String mac, String alias)
    {
        if (mac.IsNullOrEmpty()) return;
        EnsureTable();

        try
        {
            var sql = "UPDATE DeviceLease SET Alias=@Alias WHERE MacAddress=@Mac";
            _dal.Session.Execute(sql, CommandType.Text,
                _dal.Db.CreateParameter("Alias", alias ?? ""),
                _dal.Db.CreateParameter("Mac", mac));
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("LeaseTracker.UpdateAlias 失败: {0}", ex.Message);
        }
    }

    /// <summary>拉黑/解封设备</summary>
    public void SetBlocked(String mac, Boolean blocked)
    {
        if (mac.IsNullOrEmpty()) return;
        EnsureTable();

        try
        {
            var sql = "UPDATE DeviceLease SET IsBlocked=@Blocked WHERE MacAddress=@Mac";
            _dal.Session.Execute(sql, CommandType.Text,
                _dal.Db.CreateParameter("Blocked", blocked ? 1 : 0),
                _dal.Db.CreateParameter("Mac", mac));
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("LeaseTracker.SetBlocked 失败: {0}", ex.Message);
        }
    }

    /// <summary>根据 MAC 查找设备记录</summary>
    public DeviceLease FindByMac(String mac)
    {
        if (mac.IsNullOrEmpty()) return null;
        EnsureTable();

        try
        {
            var ds = _dal.Session.Query(
                "SELECT * FROM DeviceLease WHERE MacAddress=@Mac", CommandType.Text,
                _dal.Db.CreateParameter("Mac", mac));

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return RowToLease(ds.Tables[0].Rows[0]);
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("LeaseTracker.FindByMac 失败: {0}", ex.Message);
        }

        return null;
    }

    /// <summary>获取所有设备记录</summary>
    public List<DeviceLease> GetAllDevices()
    {
        var list = new List<DeviceLease>();
        EnsureTable();

        try
        {
            var ds = _dal.Session.Query("SELECT * FROM DeviceLease ORDER BY LastSeen DESC");
            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    var lease = RowToLease(row);
                    if (lease != null) list.Add(lease);
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("LeaseTracker.GetAllDevices 失败: {0}", ex.Message);
        }

        return list;
    }

    /// <summary>获取拉黑设备列表</summary>
    public List<DeviceLease> GetBlockedDevices()
    {
        var list = new List<DeviceLease>();
        EnsureTable();

        try
        {
            var ds = _dal.Session.Query("SELECT * FROM DeviceLease WHERE IsBlocked=1 ORDER BY LastSeen DESC");
            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    var lease = RowToLease(row);
                    if (lease != null) list.Add(lease);
                }
            }
        }
        catch (Exception ex)
        {
            XTrace.WriteLine("LeaseTracker.GetBlockedDevices 失败: {0}", ex.Message);
        }

        return list;
    }
    #endregion

    #region 辅助
    private static DeviceLease RowToLease(DataRow row)
    {
        try
        {
            return new DeviceLease
            {
                MacAddress = row["MacAddress"] + "",
                IpAddress = row["IpAddress"] + "",
                HostName = row["HostName"] + "",
                Alias = row["Alias"] + "",
                FirstSeen = ParseDateTime(row["FirstSeen"] + ""),
                LastSeen = ParseDateTime(row["LastSeen"] + ""),
                DailyOnlineSeconds = row["DailyOnlineSeconds"].ToLong(),
                DailyTrafficBytes = row["DailyTrafficBytes"].ToLong()
            };
        }
        catch
        {
            return null;
        }
    }

    private static DateTime ParseDateTime(String value)
    {
        if (value.IsNullOrEmpty()) return DateTime.MinValue;
        return DateTime.TryParse(value, out var dt) ? dt : DateTime.MinValue;
    }
    #endregion
}
