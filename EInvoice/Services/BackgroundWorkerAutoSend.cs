using ExternalDatabase.DataAcces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace EInvoice.Services
{
    public class BackgroundWorkerAutoSend
    {
        static FileSystemWatcher systemWatcher;
        static DataAccess db = new ExternalDatabase.DataAcces.DataAccess(StaticData.Configuration.DataBaseType, StaticData.Configuration.ConnectionString);
        static System.Timers.Timer aTimer;
        //[PermissionSet(SecurityAction.Demand,Name ="FullTurst")]
        public static void AutoSend()
        {
           
            AutoSendExcel();
            AutoSendERP();
        }
        public static void AutoSendExcel()
        {
            if (Session.SendSetting.AutoSendExcel == false)
            {
                if (systemWatcher != null)
                    systemWatcher.Dispose();
                return;
            }
            if (string.IsNullOrWhiteSpace(Session.SendSetting.FoledPathExcel))
            {
                return;
            }
            var path = Session.SendSetting.FoledPathExcel;
            if (!Directory.Exists(path))
            {
                try
                {
                    Directory.CreateDirectory(Session.SendSetting.FoledPathExcel);

                }
                catch (Exception)
                {
                    return;
                }
            }
            systemWatcher = new FileSystemWatcher();
            systemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.CreationTime;
            systemWatcher.Created += SystemWatcher_Created;
            systemWatcher.Path = Session.SendSetting.FoledPathExcel;
            systemWatcher.Filter = "*.xlsx";
            systemWatcher.EnableRaisingEvents = true;
        }

        private static async void SystemWatcher_Created(object sender, FileSystemEventArgs e)
        {

            var lst = db.GetInvoicesFormExcel(e.FullPath);

            if (lst == null) return;
            if (lst.Count == 0) return;

            ApiServices api = new ApiServices();
            await api.SendDocmument(lst);
        }
        public static  void AutoSendERP()
        {
            if (!Session.SendSetting.AutoSendERP) return;
            aTimer = new System.Timers.Timer();
            switch (Session.SendSetting.AutoSendType)
            {
                case AutoSendType.Min:
                    aTimer.Interval = TimeSpan.FromMinutes(Session.SendSetting.EachTimeForSendERP).TotalMilliseconds;
                    break;
                case AutoSendType.Hour:
                    aTimer.Interval = TimeSpan.FromHours(Session.SendSetting.EachTimeForSendERP).TotalMilliseconds; ;
                    break;
                case AutoSendType.Day:
                    aTimer.Interval = 9999;
                    break;
                default:
                    break;
            }
            aTimer.Elapsed += async (sender, e) => await ATimer_Elapsed(sender,e) ;
            aTimer.AutoReset = true;
            aTimer.Enabled = true;
            aTimer.Start();

            //await ATimer_Elapsed(null, null);
        }

        private async static Task ATimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (Session.SendSetting.AutoSendType == AutoSendType.Day)
            {
                var d = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, Session.SendSetting.EachTimeForSendERP, 0, 0);
                if (DateTime.Now.ToString("hh:mm") == d.ToString("hh:mm"))
                {
                    try
                    {

                        var lst =await db.GetListOfInvoiceByDate(DateTime.Now.AddDays(-1), DateTime.Now);
                        if (lst == null) return;
                        if (lst.Count == 0) return;
                        ApiServices api = new ApiServices();
                        await api.SendDocmument(lst);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                }

            }
            else
            {
                var lst =await db.GetListOfInvoiceByDate(DateTime.Now.AddDays(-1), DateTime.Now);
                if (lst == null) return;
                if (lst.Count == 0) return;
                ApiServices api = new ApiServices();
                await api.SendDocmument(lst);
            }
        }
    }
}
