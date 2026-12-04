using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusLiveTrack.Functions

{

    public class ProductImageProcessor

    {

        private readonly ILogger<ProductImageProcessor> _logger;

        public ProductImageProcessor(

            ILogger<ProductImageProcessor> logger)

        {

            _logger = logger;

        }

        [Function("ProductImageProcessor")]

        public void Run(

            [BlobTrigger(

                "product-images/{name}",

                Connection = "AzureWebJobsStorage"

            )] Stream myBlob,

            string name)

        {

            _logger.LogInformation(

                $"New product image uploaded: {name}"

            );

            _logger.LogInformation(

                $"Image size: {myBlob.Length} bytes"

            );

        }

    }

}
