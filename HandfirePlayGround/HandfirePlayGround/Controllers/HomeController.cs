using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HandfirePlayGround.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult ScheduleFireAndForget()
        {
            BackgroundJob.Enqueue(() => Console.WriteLine("這是一個 Fire-and-forget 任務！它會在背景立刻執行。"));
            ViewBag.Message = "Fire-and-forget 任務已排程。";
            return View("Index");
        }

        // Action 2: 排程一個 Delayed job (延遲任務)
        public ActionResult ScheduleDelayedJob()
        {
            // 在 15 秒後執行任務
            BackgroundJob.Schedule(() => Console.WriteLine("這是一個 Delayed 任務！它會在 15 秒後執行。"), TimeSpan.FromSeconds(15));
            ViewBag.Message = "Delayed 任務已排程，將在 15 秒後執行。";
            return View("Index");
        }

        // Action 3: 排程一個 Recurring job (重複性任務)
        public ActionResult ScheduleRecurringJob()
        {
            // 這裡使用 Cron 表達式，設定任務每分鐘執行一次
            RecurringJob.AddOrUpdate("my-recurring-job", () => Console.WriteLine("這是一個 Recurring 任務！它每分鐘都會執行。"), Cron.Minutely);
            ViewBag.Message = "Recurring 任務已排程，每分鐘執行一次。";
            return View("Index");
        }
    }
}