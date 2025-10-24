using System.ComponentModel.DataAnnotations;

namespace CMCS.Web.Models
{
    public enum ClaimStatus { Pending, Approved, Rejected, Settled }

    public class Claim
    {
        public int ClaimId { get; set; }

        // Lecturer who submitted the claim
        public int LecturerId { get; set; }
        public User Lecturer { get; set; } = null!;

        [Required]
        public decimal HoursWorked { get; set; }

        [Required]
        public decimal HourlyRate { get; set; }

        // Stored for reporting; always recomputed server-side too
        public decimal TotalAmount { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;

        public List<Document> Documents { get; set; } = new();
    }
}
