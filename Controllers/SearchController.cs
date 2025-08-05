using Microsoft.AspNetCore.Mvc;
using DocSearchApp.Models;

namespace DocSearchApp.Controllers
{
    public class SearchController : Controller
    {
        private readonly string rootPath;

        public SearchController(IConfiguration config)
        {
            rootPath = config["SearchSettings:RootPath"] ?? "D:\\Projects\\";
        }

        public IActionResult Index(string search = "", string path = "")
        {
            var actualPath = string.IsNullOrEmpty(path) ? rootPath : path;
            var files = GetFilesRecursive(actualPath, search);
            ViewBag.CurrentPath = actualPath; // ส่ง path ปัจจุบันไปด้วย
            return View(files);
        }

        public IActionResult Download(string filePath)
        {
            if (System.IO.File.Exists(filePath))
            {
                var bytes = System.IO.File.ReadAllBytes(filePath);
                var fileName = Path.GetFileName(filePath);
                return File(bytes, "application/octet-stream", fileName);
            }

            return NotFound();
        }
        public IActionResult ViewFile(string filePath)
{
    if (!System.IO.File.Exists(filePath))
        return NotFound();

    var fileExtension = Path.GetExtension(filePath).ToLower();
    var contentType = fileExtension switch
    {
        ".pdf" => "application/pdf",
        ".txt" => "text/plain",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        _ => "application/octet-stream"
    };

    var bytes = System.IO.File.ReadAllBytes(filePath);
    return File(bytes, contentType);
}


        private List<FileItem> GetFilesRecursive(string path, string search = "")
        {
            var items = new List<FileItem>();

            try
            {
                foreach (var dir in Directory.GetDirectories(path))
                {
                    var dirInfo = new DirectoryInfo(dir);
                    var children = new List<FileItem>(); // โหลดแค่ชื่อโฟลเดอร์ ไม่ต้องลงลึก

                    if (dirInfo.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    {
                        items.Add(new FileItem
                        {
                            Name = dirInfo.Name,
                            Path = dir,
                            IsDirectory = true,
                            Size = 0,
                            LastModified = dirInfo.LastWriteTime,
                            Children = children
                        });
                    }
                }

                foreach (var file in Directory.GetFiles(path))
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    {
                        items.Add(new FileItem
                        {
                            Name = fileInfo.Name,
                            Path = file,
                            IsDirectory = false,
                            Size = fileInfo.Length,
                            LastModified = fileInfo.LastWriteTime
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // จะ log หรือไม่ก็ได้
            }

            return items;
        }
    }
    
}
