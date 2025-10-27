using Minio;
using Minio.ApiEndpoints;
using Minio.DataModel;
using Minio.DataModel.Args;

namespace news.News.Application.Services
{
    public class MinioService
    {
        private readonly MinioClient _minioClient;
        private readonly string _bucketName;

        public MinioService(IConfiguration config)
        {
            var endpoint = config["Minio:Endpoint"];
            var accessKey = config["Minio:AccessKey"];
            var secretKey = config["Minio:SecretKey"];
            _bucketName = config["Minio:Bucket"] ?? "uploads";

            _minioClient = (MinioClient)new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .WithSSL(Convert.ToBoolean(config["Minio:WithSSL"]))
                .Build();
        }


        public async Task EnsureBucketExistsAsync()
        {
            bool found = await _minioClient.BucketExistsAsync(
                new BucketExistsArgs().WithBucket(_bucketName)
            );

            if (!found)
                await _minioClient.MakeBucketAsync(
                    new MakeBucketArgs().WithBucket(_bucketName)
                );
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            await EnsureBucketExistsAsync();

            if (file == null || file.Length == 0)
                throw new ArgumentException("File bo‘sh bo‘lishi mumkin emas.");

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            using (var stream = file.OpenReadStream())
            {
                var putObjectArgs = new PutObjectArgs()
                    .WithBucket(_bucketName)
                    .WithObject(fileName)
                    .WithStreamData(stream)
                    .WithObjectSize(stream.Length)
                    .WithContentType(file.ContentType);

                await _minioClient.PutObjectAsync(putObjectArgs);
            }

            // Yuklangan faylning to‘liq URL manzilini qaytaramiz
            return $"http://localhost:9000/{_bucketName}/{fileName}";
        }

        public async Task DownloadFileAsync(string fileName, string savePath)
        {
            await _minioClient.GetObjectAsync(new GetObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileName)
                .WithFile(savePath)
            );
        }

        public async Task<List<Item>> ListFilesAsync()
        {
            var list = new List<Item>();
            IObservable<Item> observable = _minioClient.ListObjectsAsync(
                new ListObjectsArgs().WithBucket(_bucketName)
            );

            var tcs = new TaskCompletionSource<List<Item>>();
            observable.Subscribe(
                item => list.Add(item),
                ex => tcs.TrySetException(ex),
                () => tcs.TrySetResult(list)
            );
            return await tcs.Task;
        }

        public async Task DeleteFileAsync(string fileName)
        {
            await _minioClient.RemoveObjectAsync(
                new RemoveObjectArgs().WithBucket(_bucketName).WithObject(fileName)
            );
        }
    }
}

