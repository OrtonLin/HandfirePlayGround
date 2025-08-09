using Hangfire;
using Microsoft.Owin;
using Owin;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

[assembly: OwinStartup(typeof(HandfirePlayGround.Startup))]
namespace HandfirePlayGround
{
    public class Startup
    {
        // 從 Web.config 讀取連線字串
        public void Configuration(IAppBuilder app)
        {
            // 從 Web.config 讀取連線字串
            string connectionString = ConfigurationManager.ConnectionStrings["HangfireConnection"].ConnectionString;

            // 1. 設定 Hangfire 使用 SQL Server 作為儲存
            GlobalConfiguration.Configuration.UseSqlServerStorage(connectionString);

            // 2. 使用 Hangfire 的儀表板
            app.UseHangfireDashboard();

            // 3. 啟動 Hangfire Server
            app.UseHangfireServer();
        }
    }
}