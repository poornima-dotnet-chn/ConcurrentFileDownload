using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace ConcurrentFileDownload
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Concurrent File Download Demo ===\n");

            // Step 1: Create a list of URLs to download
            List<string> urls = new List<string>
            {
                "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
                "https://www.learningcontainer.com/wp-content/uploads/2020/04/sample-text-file.txt",
                "https://jsonplaceholder.typicode.com/posts",
                "https://via.placeholder.com/150",
                "https://file-examples.com/storage/fe77e15b4fae1b9a9b981c9/2017/10/file-example_PNG_500kB.png"
            };

            // Step 2: Create HttpClient (reusable for multiple requests)
            using HttpClient client = new HttpClient();

            // Step 3: Measure time
            Stopwatch stopwatch = Stopwatch.StartNew();

            // Step 4: Start a Task for each download
            List<Task> downloadTasks = new List<Task>();

            foreach (var url in urls)
            {
                downloadTasks.Add(Task.Run(() => DownloadFileAsync(client, url)));
            }

            // Step 5: Wait for all downloads to complete
            await Task.WhenAll(downloadTasks);

            stopwatch.Stop();
            Console.WriteLine($"\n All files downloaded successfully in {stopwatch.ElapsedMilliseconds} ms");
        }

        // Helper Method: Download a single file asynchronously
        static async Task DownloadFileAsync(HttpClient client, string url)
        {
            try
            {
                Console.WriteLine($"Starting download: {url}");

                // Get file bytes from URL
                byte[] fileBytes = await client.GetByteArrayAsync(url);

                // Extract file name from URL
                string fileName = Path.GetFileName(url);
                if (string.IsNullOrEmpty(fileName))
                    fileName = "download_" + Guid.NewGuid().ToString() + ".dat";

                // Save to current directory
                await File.WriteAllBytesAsync(fileName, fileBytes);

                Console.WriteLine($" Downloaded: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error downloading {url}: {ex.Message}");
            }
        }
    }
}
