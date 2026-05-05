using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using o.sproject.Models;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace o.sproject.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult FileUpload()
    {
        return View();
    }

    [HttpPost]
    public IActionResult FileUpload(IFormFile uploadedFile)
    {
        if (uploadedFile != null && uploadedFile.Length > 0)
        {
            ViewBag.FileName = uploadedFile.FileName;
            ViewBag.FileSize = uploadedFile.Length;
            ViewBag.ContentType = uploadedFile.ContentType;
            ViewBag.Message = "File uploaded successfully!";
        }
        else
        {
            ViewBag.Message = "Please select a file to upload.";
        }
        return View();
    }

    [HttpGet]
    public IActionResult Threads()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ThreadsDemo()
    {
        int numTasks = 100;
        int incrementsPerTask = 1000;
        
        // 1. Without Lock
        int counterWithoutLock = 0;
        Task[] tasksWithoutLock = new Task[numTasks];
        for (int i = 0; i < numTasks; i++)
        {
            tasksWithoutLock[i] = Task.Run(() =>
            {
                for (int j = 0; j < incrementsPerTask; j++)
                {
                    counterWithoutLock++; // Race condition
                }
            });
        }
        await Task.WhenAll(tasksWithoutLock);

        // 2. With Lock
        int counterWithLock = 0;
        object lockObj = new object();
        Task[] tasksWithLock = new Task[numTasks];
        for (int i = 0; i < numTasks; i++)
        {
            tasksWithLock[i] = Task.Run(() =>
            {
                for (int j = 0; j < incrementsPerTask; j++)
                {
                    lock (lockObj)
                    {
                        counterWithLock++; // Safe
                    }
                }
            });
        }
        await Task.WhenAll(tasksWithLock);

        ViewBag.ExpectedCount = numTasks * incrementsPerTask;
        ViewBag.WithoutLockResult = counterWithoutLock;
        ViewBag.WithLockResult = counterWithLock;

        return View("Threads");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
