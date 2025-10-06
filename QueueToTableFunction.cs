using System;
using System.Threading.Tasks;
using Azure.Data.Tables;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;

namespace AzureQueueToTable
{
    public class QueueToTableFunction
    {
        [FunctionName("QueueToTableFunction")]
        public async Task Run(
            [QueueTrigger("%Queues:MyQueueName%", Connection = "AzureWebJobsStorage")] string queueItem,
            ILogger log)
        {
            log.LogInformation($"Processing queue item: {queueItem}");

            // Read the storage connection string
            string storageConnectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

            // Create TableClient
            string tableName = Environment.GetEnvironmentVariable("Tables:MyTableName") ?? "Products";
            TableClient tableClient = new TableClient(storageConnectionString, tableName);
            await tableClient.CreateIfNotExistsAsync();

            // Create a new ProductEntity
            var product = new ProductEntity
            {
                PartitionKey = "default",
                RowKey = Guid.NewGuid().ToString(),
                Name = queueItem,
                Quantity = 1,
                Price = 100.0m,
                Clearance = false
            };

            // Insert or update the entity in the table
            await tableClient.UpsertEntityAsync(product);

            log.LogInformation($"Queue item '{queueItem}' added to table '{tableName}' successfully.");
        }
    }
}
