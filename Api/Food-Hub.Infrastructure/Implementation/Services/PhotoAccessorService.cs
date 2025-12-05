using Amazon.S3;
using Amazon.S3.Model;
using Food_Hub.Application.Abstraction.InfrastructureRelatedServices;
using Food_Hub.Application.Models.Dto.Photo;
using Food_Hub.Application.Models.Input.Photo;
using Food_Hub.Core.Enums;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Food_Hub.Infrastructure.Services
{
	/// <summary>
	/// AWS S3-based photo storage service.
	/// Uploads images to S3 in organized folders (users/, merchants/, food/).
	/// </summary>
	public class PhotoAccessorService : IPhotoAccessorService
	{
		private readonly IAmazonS3 _s3Client;
		private readonly string _bucketName;
		private readonly string _region;

		public PhotoAccessorService(IAmazonS3 s3Client, IConfiguration configuration)
		{
			_s3Client = s3Client;
			_bucketName = configuration["AWS:BucketName"];
			_region = configuration["AWS:Region"];
		}

		/// <summary>
		/// Uploads a single user photo (customer or merchant profile picture) to S3.
		/// </summary>
		public async Task<PhotoResultDto> AddPhoto(AddPhotoInput input)
		{
			if (input.file == null || input.file.Length == 0)
			{
				return new PhotoResultDto { Message = "File is empty" };
			}

			try
			{
				// Determine folder based on user type
				string folder = input.UserType == UserType.Customer ? "users" : "merchants";
				string fileName = $"{Guid.NewGuid()}_{input.file.FileName}";
				string key = $"{folder}/{fileName}";

				await using var stream = input.file.OpenReadStream();

				var putRequest = new PutObjectRequest
				{
					BucketName = _bucketName,
					Key = key,
					InputStream = stream,
					ContentType = input.file.ContentType,
					CannedACL = S3CannedACL.PublicRead // Make it publicly readable
				};

				var response = await _s3Client.PutObjectAsync(putRequest);

				if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
				{
					string url = $"https://{_bucketName}.s3.{_region}.amazonaws.com/{key}";
					return new PhotoResultDto
					{
						IsSuccess = true,
						Message = "Uploaded Successfully",
						PublicId = key,
						Url = url
					};
				}

				return new PhotoResultDto { Message = "Upload Failed" };
			}
			catch (Exception ex)
			{
				return new PhotoResultDto { Message = $"Upload Failed: {ex.Message}" };
			}
		}

		/// <summary>
		/// Deletes a photo from S3 using its public ID (S3 key).
		/// </summary>
		public async Task<string> DeletePhoto(string publicId)
		{
			try
			{
				var deleteRequest = new DeleteObjectRequest
				{
					BucketName = _bucketName,
					Key = publicId
				};

				var response = await _s3Client.DeleteObjectAsync(deleteRequest);
				return response.HttpStatusCode == System.Net.HttpStatusCode.NoContent ? "Deleted" : "Failed";
			}
			catch (Exception ex)
			{
				return $"Delete Failed: {ex.Message}";
			}
		}

		/// <summary>
		/// Uploads multiple product photos to S3 in the "food/" folder.
		/// </summary>
		public async Task<List<PhotoResultDto>> AddProductPhotos(AddProductPhotosInput input)
		{
			var photos = new List<PhotoResultDto>();

			if (input.Files == null || input.Files.Count == 0)
			{
				photos.Add(new PhotoResultDto { Message = "No files received" });
				return photos;
			}

			foreach (var file in input.Files)
			{
				if (file == null || file.Length == 0)
				{
					photos.Add(new PhotoResultDto { Message = "One of the files is empty" });
					continue;
				}

				try
				{
					string fileName = $"{Guid.NewGuid()}_{file.FileName}";
					string key = $"food/{fileName}";

					await using var stream = file.OpenReadStream();

					var putRequest = new PutObjectRequest
					{
						BucketName = _bucketName,
						Key = key,
						InputStream = stream,
						ContentType = file.ContentType,
						CannedACL = S3CannedACL.PublicRead
					};

					var response = await _s3Client.PutObjectAsync(putRequest);

					if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
					{
						string url = $"https://{_bucketName}.s3.{_region}.amazonaws.com/{key}";
						photos.Add(new PhotoResultDto
						{
							IsSuccess = true,
							Message = "Uploaded Successfully",
							PublicId = key,
							Url = url
						});
					}
					else
					{
						photos.Add(new PhotoResultDto { Message = "Upload failed for a file" });
					}
				}
				catch (Exception ex)
				{
					photos.Add(new PhotoResultDto { Message = $"Upload failed: {ex.Message}" });
				}
			}

			return photos;
		}
	}
}
