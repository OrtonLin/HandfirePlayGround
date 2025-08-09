using Hangfire;
using Hangfire.SqlServer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace HandfirePlayGround
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // 從 Web.config 讀取連線字串
            string connectionString = ConfigurationManager.ConnectionStrings["HangfireConnection"].ConnectionString;

            // 1. 設定 Hangfire 使用 SQL Server 作為其持久化儲存
            //    它會在第一次執行時自動創建所需的表格
            GlobalConfiguration.Configuration.UseSqlServerStorage(connectionString);

            // 2. 啟動 Hangfire Server
            //    這個 Server 會持續輪詢資料庫以執行排程好的任務
            new BackgroundJobServer();
        }
    }
}
