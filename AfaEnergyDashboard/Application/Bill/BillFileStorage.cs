using System.Net;
using System.Text;
using AfaEnergyDashboard.Application.Utilities;

namespace AfaEnergyDashboard.Application.Bill
{
    public static class BillFileStorage
    {
        public const string UploadRoot = "wwwroot/upload/bill";

        public static string DirectoryFor(long billId) => Path.Combine(UploadRoot, billId.ToString());

        public static string PhysicalPath(long billId, string fileName) =>
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload", "bill", billId.ToString(), fileName);

        public static void DeleteStoredFile(long billId, string fileName)
        {
            if (billId <= 0 || string.IsNullOrWhiteSpace(fileName))
                return;

            FileExtensions.DeleteFile(Path.Combine(DirectoryFor(billId), Path.GetFileName(fileName)));
        }

        public static string SafeExtension(string originalFileName)
        {
            var ext = Path.GetExtension(originalFileName ?? string.Empty);
            if (ext.Length < 2 || ext.Length > 11)
                return string.Empty;

            for (var i = 1; i < ext.Length; i++)
            {
                if (!char.IsLetterOrDigit(ext[i]))
                    return string.Empty;
            }

            return ext.ToLowerInvariant();
        }

        public static string BuildSummary(IEnumerable<ViewModels.BillFileViewModel> files)
        {
            if (files == null)
                return null;

            var items = files.Where(x => x != null && x.Id > 0).ToList();
            if (items.Count == 0)
                return null;

            var sb = new StringBuilder();
            foreach (var file in items)
            {
                var name = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(file.OriginalFileName) ? "فایل" : file.OriginalFileName)
                    .Replace("#", "&#35;");
                sb.Append("<a href=\"/Admin/Bill/DownloadBillFile/")
                    .Append(file.Id)
                    .Append("\" target=\"_blank\"><i class=\"fal fa-paperclip\"></i> ")
                    .Append(name)
                    .Append("</a><br/>");
            }

            return sb.ToString();
        }
    }
}
