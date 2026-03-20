using Amazon;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2;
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
using System.Diagnostics;
using System.Windows.Navigation;
using System.ComponentModel;
using ebook_reader;

namespace ebook_reader
{
    /// <summary>
    /// Interaction logic for BookShelf.xaml
    /// </summary>
    public partial class BookShelf : Window, INotifyPropertyChanged
    {
        private AmazonDynamoDBClient _client;
        private DynamoDBContext _context;
        private string _userId;
        private bool _isEmailLinkClicked = false;

        public BookShelf(string userId)
        {
            InitializeComponent();
            _userId = userId;
            txtUserEmail.Text = _userId;
            _client = new AmazonDynamoDBClient();
            _context = new DynamoDBContext(_client);
            DataContext = this;
            emailLink.NavigateUri = new Uri($"mailto:{_userId}");
            LoadBooks();
        }

        private async void LoadBooks()
        {
            var queryRequest = new Amazon.DynamoDBv2.Model.QueryRequest
            {
                TableName = "Bookshelf",
                KeyConditionExpression = "UserID = :v_userId",
                ExpressionAttributeValues = new Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue> {
                { ":v_userId", new Amazon.DynamoDBv2.Model.AttributeValue { S = _userId } }
            },
                ScanIndexForward = false
            };

            try
            {
                var result = await _client.QueryAsync(queryRequest);

                if (result.Items.Count > 0)
                {
                    List<Book> books = result.Items.Select(item => new Book
                    {
                        Title = item["Title"].S,
                        Author = item["Author"].S,
                        URL = item["URL"].S,
                        BookmarkPage = int.Parse(item["BookmarkPage"].N),
                        LastBookmarkTime = DateTime.Parse(item["LastBookmarkTime"].S),
                        BookID = item["BookID"].S
                    }).OrderByDescending(b => b.LastBookmarkTime).ToList();

                    BookList.ItemsSource = books;
                }
                else
                {
                    MessageBox.Show("No books found for this user.");
                }
            }catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}");
            }
        }

        public Brush EmailLinkColor => _isEmailLinkClicked ? Brushes.Purple : Brushes.Blue;
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void EmailLink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("mailto:" + txtUserEmail.Text) { UseShellExecute = true });

            _isEmailLinkClicked = true;
            OnPropertyChanged(nameof(EmailLinkColor));
            e.Handled = true;
        }

        private void BookList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (BookList.SelectedItem is Book selectedBook)
            {
                Reading readerWindow = new Reading(selectedBook, _userId);
                readerWindow.Show();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}