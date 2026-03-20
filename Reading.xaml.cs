using ebook_reader;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.S3;
using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ebook_reader
{
    /// <summary>
    /// Interaction logic for Reading.xaml
    /// </summary>
    public partial class Reading : Window
    {
        
        private AmazonS3Client _s3Client;
        private AmazonDynamoDBClient _dynamoDBClient;
        private Book _book;
        private string _userId;
        private MemoryStream _documentStream;
        private int _currentPage;

        public Reading(Book book, string userId)
        {
            InitializeComponent();
            _book = book;
            _userId = userId;
            //MessageBox.Show($"Trying to access key: {_book.URL}");
            _s3Client = new AmazonS3Client();
            _dynamoDBClient = new AmazonDynamoDBClient();
            LoadBook();

            this.Closing += Window_Closing;
        }

        private async void LoadBook()
        {
            string fullUrl = _book.URL;
            string baseUrl = "https://ebook-storage-bucket.s3.amazonaws.com/";

            // Remove the base URL from the full URL to get the object key
            string encodedKey = fullUrl.Replace(baseUrl, "");

            // Decode the URL-encoded string
            string decodedKey = Uri.UnescapeDataString(encodedKey);
            decodedKey = decodedKey.Replace("+", " ");

            var request = new GetObjectRequest
            {
                BucketName = "ebook-storage-bucket",
                Key = decodedKey
            };

            try
            {
                using (var response = await _s3Client.GetObjectAsync(request))
                {
                        _documentStream = new MemoryStream();
                        response.ResponseStream.CopyTo(_documentStream);
                        _documentStream.Position = 0; 
                        pdfViewer.Load(_documentStream);
                        pdfViewer.GotoPage(_book.BookmarkPage);
                        _currentPage = _book.BookmarkPage;

                    pdfViewer.CurrentPageChanged += PdfViewer_PageChanged;
                }
            }
            catch (AmazonS3Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void PdfViewer_PageChanged(object sender, EventArgs e)
        {
            _currentPage = pdfViewer.CurrentPage;
        }

        private async void BookmarkButton_Click(object sender, RoutedEventArgs e)
        {
            //int currentPage = pdfViewer.CurrentPage;
            DateTime currentTime = DateTime.UtcNow;

            TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            DateTime currentTimeEastern = TimeZoneInfo.ConvertTimeFromUtc(currentTime, easternZone);

            var updateRequest = new Amazon.DynamoDBv2.Model.UpdateItemRequest
            {
                TableName = "Bookshelf",
                Key = new Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue> {
            { "UserID", new Amazon.DynamoDBv2.Model.AttributeValue { S = _userId } },
            { "BookID", new Amazon.DynamoDBv2.Model.AttributeValue { S = _book.BookID } }
        },
                UpdateExpression = "SET BookmarkPage = :page, LastBookmarkTime = :time",
                ExpressionAttributeValues = new Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue> {
            { ":page", new Amazon.DynamoDBv2.Model.AttributeValue { N = _currentPage.ToString() } },
            { ":time", new Amazon.DynamoDBv2.Model.AttributeValue { S = currentTimeEastern.ToString("o") } }
        }
            };

            await _dynamoDBClient.UpdateItemAsync(updateRequest);
            _book.BookmarkPage = _currentPage;
            MessageBox.Show("Bookmark saved successfully!");
        }



        private async void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            DateTime currentTime = DateTime.UtcNow;

            TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            DateTime currentTimeEastern = TimeZoneInfo.ConvertTimeFromUtc(currentTime, easternZone);

            var updateRequest = new Amazon.DynamoDBv2.Model.UpdateItemRequest
            {
                TableName = "Bookshelf",
                Key = new Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue> {
                { "UserID", new Amazon.DynamoDBv2.Model.AttributeValue { S = _userId } },
                { "BookID", new Amazon.DynamoDBv2.Model.AttributeValue { S = _book.BookID } }
            },
                UpdateExpression = "SET BookmarkPage = :page, LastBookmarkTime = :time",
                ExpressionAttributeValues = new Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue> {
                { ":page", new Amazon.DynamoDBv2.Model.AttributeValue { N = _currentPage.ToString() } },
                { ":time", new Amazon.DynamoDBv2.Model.AttributeValue { S = currentTimeEastern.ToString("o") } }
            }
            };

            await _dynamoDBClient.UpdateItemAsync(updateRequest);
            _book.BookmarkPage = _currentPage;
        }
    }
}
