namespace CMCS.Web.Models
{
    public class Document
    {
        public int DocumentId { get; set; }
        public int ClaimId { get; set; }
        public Claim Claim { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string StoredFilePath { get; set; } = null!;
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
        public string FileType { get; set; } = null!;
    }
}