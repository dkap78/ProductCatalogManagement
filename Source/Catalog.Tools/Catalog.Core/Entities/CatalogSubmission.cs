namespace Catalog.Core.Entities
{
    public class CatalogSubmission
    {
        #region Properties
        public int SubmissionId { get; set; }

        public int CatalogId { get; set; }

        public string SubmittedByEmail { get; set; } = string.Empty;

        public DateTime SubmittedOn { get; set; }

        public int TotalProducts { get; set; }

        public decimal EstimatedTotalCost { get; set; }
        #endregion
    }
}