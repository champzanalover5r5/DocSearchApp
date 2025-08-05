namespace DocSearchApp.Models
{
    public class FileItem
    {
        public string? Name { get; set; }
        public string? Path { get; set; }
        public bool IsDirectory { get; set; }
        public long Size { get; set; }
        public DateTime LastModified { get; set; }
        public List<FileItem> Children { get; set; } = new();
    }
}
