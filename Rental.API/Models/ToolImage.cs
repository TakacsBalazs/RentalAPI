namespace Rental.API.Models
{
	public class ToolImage
	{
        public int Id { get; set; }

        public string BlobName { get; set; } = string.Empty;

        public int ToolId { get; set; }
        public Tool Tool { get; set; }
    }
}
