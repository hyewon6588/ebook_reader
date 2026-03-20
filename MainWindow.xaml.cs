using ebook_reader;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ebook_reader
{

    public partial class MainWindow : Window
    {

        private static readonly string region = "us-east-1";

        private AmazonDynamoDBClient dynamoDBClient;
        private DynamoDBContext dbContext;

        public MainWindow()
        {
            InitializeComponent();

            AmazonDynamoDBConfig config = new AmazonDynamoDBConfig
            {
                RegionEndpoint = Amazon.RegionEndpoint.GetBySystemName(region)
            };
            dynamoDBClient = new AmazonDynamoDBClient(awsAccessKeyId, awsSecretAccessKey, config);
            dbContext = new DynamoDBContext(dynamoDBClient);
        }

        private async void OnLoginClick(object sender, RoutedEventArgs e)
        {
            try {
                string userId = tbxUserName.Text;
                string password = tbxPassword.Password;
               
                if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password.");
                    return;
                }

            // Authenticate the user
            //bool isAuthenticated = await AuthenticateUser(userName, password);
            var user = await ValidateUser(userId, password);
            
            if (user != null)
            {
                MessageBox.Show("Login successful!");

                BookShelf bookshelfWindow = new BookShelf(user.UserID);
                bookshelfWindow.Show();
                this.Close();
            }
            
            else
            {
                MessageBox.Show("Invalid credentials, please try again.");
            }
        }catch (Exception ex)
        {
            MessageBox.Show($"An error occurred: {ex.Message}");
        }
    }

    private async Task<User> ValidateUser(string userId, string password)
    {         
        // Query the DynamoDB Users table to validate user credentials
        var queryRequest = new Amazon.DynamoDBv2.Model.QueryRequest
        {
            TableName = "Bookshelf",
            KeyConditionExpression = "UserID = :v_userId",
            ExpressionAttributeValues = new Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue> {
                { ":v_userId", new Amazon.DynamoDBv2.Model.AttributeValue { S = userId } }
            }
        };

        var result = await dynamoDBClient.QueryAsync(queryRequest);
            
        if (result.Items.Count > 0)
        {
            var dbUser = result.Items.First();
            string dbPassword = dbUser["Password"].S;

            // Check if password matches
            if (password == dbPassword)
            {
                return new User
                {
                    UserID = dbUser["UserID"].S
                };
            }
        }
            return null; // If user not found or password mismatch
        }
    }
}