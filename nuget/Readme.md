Gas Prices API
============

Gas Prices returns average retail gasoline, diesel and LPG prices from official weekly government surveys for the US, the UK, all 27 EU countries and the EU average. Pass a country, or a US state, region or city, to get the latest week with week-over-week and year-over-year changes, in any currency, per liter or per gallon.


[![NuGet version](https://img.shields.io/nuget/v/APIVerve.API.GasPrices.svg)](https://www.nuget.org/packages/APIVerve.API.GasPrices)

This is a .NET wrapper for the [Gas Prices API](https://apiverve.com/marketplace/gasprices?utm_source=nuget&utm_medium=referral&utm_content=readme)

---

## Installation

Using the .NET CLI:
```
dotnet add package APIVerve.API.GasPrices
```

Using the Package Manager:
```
nuget install APIVerve.API.GasPrices
```

Using the Package Manager Console:
```
Install-Package APIVerve.API.GasPrices
```

From within Visual Studio:

1. Open the Solution Explorer
2. Right-click on a project within your solution
3. Click on Manage NuGet Packages
4. Click on the Browse tab and search for "APIVerve.API.GasPrices"
5. Click on the APIVerve.API.GasPrices package, select the appropriate version in the right-tab and click Install

---

## Configuration

Before using the Gas Prices API client, you have to setup your account and obtain your API Key.
You can get it by signing up at [https://apiverve.com](https://apiverve.com?utm_source=nuget&utm_medium=referral&utm_content=readme)

---

## Quick Start

Here's a simple example to get you started quickly:

```csharp
using System;
using APIVerve.API.GasPrices;

class Program
{
    static async Task Main(string[] args)
    {
        // Initialize the API client
        var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");

        var queryOptions = new GasPricesQueryOptions {
            Country = "US",
            Area = "CA",
            Currency = "USD",
            Unit = "liter",
            Date = "2024-06-15"
        };

        // Make the API call
        try
        {
            var response = await apiClient.ExecuteAsync(queryOptions);

            if (response.Error != null)
            {
                Console.WriteLine($"API Error: {response.Error}");
            }
            else
            {
                Console.WriteLine("Success!");
                // Access response data using the strongly-typed ResponseObj properties
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response, Newtonsoft.Json.Formatting.Indented));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
        }
    }
}
```

---

## Usage

The Gas Prices API documentation is found here: [https://docs.apiverve.com/ref/gasprices](https://docs.apiverve.com/ref/gasprices?utm_source=nuget&utm_medium=referral&utm_content=readme).
You can find parameters, example responses, and status codes documented here.

### Setup

###### Authentication
Gas Prices API uses API Key-based authentication. When you create an instance of the API client, you can pass your API Key as a parameter.

```csharp
// Create an instance of the API client
var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");
```

---

## Usage Examples

### Basic Usage (Async/Await Pattern - Recommended)

The modern async/await pattern provides the best performance and code readability:

```csharp
using System;
using System.Threading.Tasks;
using APIVerve.API.GasPrices;

public class Example
{
    public static async Task Main(string[] args)
    {
        var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");

        var queryOptions = new GasPricesQueryOptions {
            Country = "US",
            Area = "CA",
            Currency = "USD",
            Unit = "liter",
            Date = "2024-06-15"
        };

        var response = await apiClient.ExecuteAsync(queryOptions);

        if (response.Error != null)
        {
            Console.WriteLine($"Error: {response.Error}");
        }
        else
        {
            Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response, Newtonsoft.Json.Formatting.Indented));
        }
    }
}
```

### Synchronous Usage

If you need to use synchronous code, you can use the `Execute` method:

```csharp
using System;
using APIVerve.API.GasPrices;

public class Example
{
    public static void Main(string[] args)
    {
        var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");

        var queryOptions = new GasPricesQueryOptions {
            Country = "US",
            Area = "CA",
            Currency = "USD",
            Unit = "liter",
            Date = "2024-06-15"
        };

        var response = apiClient.Execute(queryOptions);

        if (response.Error != null)
        {
            Console.WriteLine($"Error: {response.Error}");
        }
        else
        {
            Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response, Newtonsoft.Json.Formatting.Indented));
        }
    }
}
```

---

## Error Handling

The API client provides comprehensive error handling. Here are some examples:

### Handling API Errors

```csharp
using System;
using System.Threading.Tasks;
using APIVerve.API.GasPrices;

public class Example
{
    public static async Task Main(string[] args)
    {
        var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");

        var queryOptions = new GasPricesQueryOptions {
            Country = "US",
            Area = "CA",
            Currency = "USD",
            Unit = "liter",
            Date = "2024-06-15"
        };

        try
        {
            var response = await apiClient.ExecuteAsync(queryOptions);

            // Check for API-level errors
            if (response.Error != null)
            {
                Console.WriteLine($"API Error: {response.Error}");
                Console.WriteLine($"Status: {response.Status}");
                return;
            }

            // Success - use the data
            Console.WriteLine("Request successful!");
            Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response, Newtonsoft.Json.Formatting.Indented));
        }
        catch (ArgumentException ex)
        {
            // Invalid API key or parameters
            Console.WriteLine($"Invalid argument: {ex.Message}");
        }
        catch (System.Net.Http.HttpRequestException ex)
        {
            // Network or HTTP errors
            Console.WriteLine($"Network error: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Other errors
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
```

### Comprehensive Error Handling with Retry Logic

```csharp
using System;
using System.Threading.Tasks;
using APIVerve.API.GasPrices;

public class Example
{
    public static async Task Main(string[] args)
    {
        var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");

        // Configure retry behavior (max 3 retries)
        apiClient.SetMaxRetries(3);        // Retry up to 3 times (default: 0, max: 3)
        apiClient.SetRetryDelay(2000);     // Wait 2 seconds between retries

        var queryOptions = new GasPricesQueryOptions {
            Country = "US",
            Area = "CA",
            Currency = "USD",
            Unit = "liter",
            Date = "2024-06-15"
        };

        try
        {
            var response = await apiClient.ExecuteAsync(queryOptions);

            if (response.Error != null)
            {
                Console.WriteLine($"API Error: {response.Error}");
            }
            else
            {
                Console.WriteLine("Success!");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response, Newtonsoft.Json.Formatting.Indented));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed after retries: {ex.Message}");
        }
    }
}
```

---

## Advanced Features

### Custom Headers

Add custom headers to your requests:

```csharp
var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");

// Add custom headers
apiClient.AddCustomHeader("X-Custom-Header", "custom-value");
apiClient.AddCustomHeader("X-Request-ID", Guid.NewGuid().ToString());

var queryOptions = new GasPricesQueryOptions {
    Country = "US",
    Area = "CA",
    Currency = "USD",
    Unit = "liter",
    Date = "2024-06-15"
};

var response = await apiClient.ExecuteAsync(queryOptions);

// Remove a header
apiClient.RemoveCustomHeader("X-Custom-Header");

// Clear all custom headers
apiClient.ClearCustomHeaders();
```

### Request Logging

Enable logging for debugging:

```csharp
var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]", isDebug: true);

// Or use a custom logger
apiClient.SetLogger(message =>
{
    Console.WriteLine($"[LOG] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
});

var queryOptions = new GasPricesQueryOptions {
    Country = "US",
    Area = "CA",
    Currency = "USD",
    Unit = "liter",
    Date = "2024-06-15"
};

var response = await apiClient.ExecuteAsync(queryOptions);
```

### Retry Configuration

Customize retry behavior for failed requests:

```csharp
var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]");

// Set retry options
apiClient.SetMaxRetries(3);           // Retry up to 3 times (default: 0, max: 3)
apiClient.SetRetryDelay(1500);        // Wait 1.5 seconds between retries (default: 1000ms)

var queryOptions = new GasPricesQueryOptions {
    Country = "US",
    Area = "CA",
    Currency = "USD",
    Unit = "liter",
    Date = "2024-06-15"
};

var response = await apiClient.ExecuteAsync(queryOptions);
```

### Dispose Pattern

The API client implements `IDisposable` for proper resource cleanup:

```csharp
var queryOptions = new GasPricesQueryOptions {
    Country = "US",
    Area = "CA",
    Currency = "USD",
    Unit = "liter",
    Date = "2024-06-15"
};

using (var apiClient = new GasPricesAPIClient("[YOUR_API_KEY]"))
{
    var response = await apiClient.ExecuteAsync(queryOptions);
    Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(response, Newtonsoft.Json.Formatting.Indented));
}
// HttpClient is automatically disposed here
```

---

## Example Response

```json
{
  "status": "ok",
  "error": null,
  "data": {
    "country": "US",
    "countryName": "United States",
    "area": "US",
    "areaName": "United States",
    "areaType": "national",
    "week": "2026-12-07",
    "currency": "USD",
    "unit": "gallon",
    "prices": {
      "regular": 3.464,
      "midgrade": 4.106,
      "premium": 4.504,
      "diesel": 5.286,
      "allGrades": 3.606,
      "lpg": null
    },
    "changeDirection": "down",
    "previousWeek": "2026-11-30",
    "weeklyChange": {
      "regular": -0.041,
      "midgrade": -0.051,
      "premium": -0.058,
      "diesel": -0.188,
      "allGrades": -0.044,
      "lpg": null
    },
    "yearAgoWeek": "2025-12-08",
    "yearlyChange": {
      "regular": 0.524,
      "midgrade": 0.581,
      "premium": 0.614,
      "diesel": 1.621,
      "allGrades": 0.536,
      "lpg": null
    },
    "requestedArea": null,
    "resolvedFrom": null,
    "note": null,
    "dieselSource": null,
    "nativeCurrency": "USD",
    "nativeUnit": "gallon",
    "exchangeRate": 1
  }
}
```

---

## Customer Support

Need any assistance? [Get in touch with Customer Support](https://apiverve.com/contact?utm_source=nuget&utm_medium=referral&utm_content=readme).

---

## Updates
Stay up to date by following [@apiverveHQ](https://twitter.com/apiverveHQ) on Twitter.

---

## Legal

All usage of the APIVerve website, API, and services is subject to the [APIVerve Terms of Service](https://apiverve.com/terms?utm_source=nuget&utm_medium=referral&utm_content=readme) and all legal documents and agreements.

---

## License
Licensed under the MIT License (MIT)

Copyright (&copy;) 2026 APIVerve, and EvlarSoft LLC

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
