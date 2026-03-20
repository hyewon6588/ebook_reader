using Amazon.DynamoDBv2.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ebook_reader
{
    [DynamoDBTable("Bookshelf")]
    public class User
    {
        [DynamoDBHashKey]  // Partition key
        public string UserID { get; set; }

        [DynamoDBRangeKey]  // Sort key
        public string BookID { get; set; }

        [DynamoDBProperty]
        public string Password { get; set; }

        [DynamoDBProperty]
        public string Title { get; set; }

        [DynamoDBProperty]
        public string Author { get; set; }

        [DynamoDBProperty]
        public int BookmarkPage { get; set; }

        [DynamoDBProperty]
        public DateTime LastBookmarkTime { get; set; }

        [DynamoDBProperty]
        public string URL { get; set; }
    }
}
