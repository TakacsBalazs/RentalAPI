using Rental.API.Common;

namespace Rental.API.Services
{
	public interface IAzureBlobService
	{
		Task<Result<string>> UploadAsync(Stream stream, string fileName, string folderName, string contentType);

		Task DeleteAsync(string folderName, string blobName);

		string GetProtectedUrl(string folderName, string blobName);
	}
}
