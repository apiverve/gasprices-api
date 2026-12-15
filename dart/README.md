# Gas Prices API - Dart/Flutter Client

Gas Prices returns average retail gasoline, diesel and LPG prices from official weekly government surveys for the US, the UK, all 27 EU countries and the EU average. Pass a country, or a US state, region or city, to get the latest week with week-over-week and year-over-year changes, in any currency, per liter or per gallon.

[![pub package](https://img.shields.io/pub/v/apiverve_gasprices.svg)](https://pub.dev/packages/apiverve_gasprices)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

This is the Dart/Flutter client for the [Gas Prices API](https://apiverve.com/marketplace/gasprices?utm_source=dart&utm_medium=referral&utm_content=readme).

## Installation

Add this to your `pubspec.yaml`:

```yaml
dependencies:
  apiverve_gasprices: ^1.2.8
```

Then run:

```bash
dart pub get
# or for Flutter
flutter pub get
```

## Usage

```dart
import 'package:apiverve_gasprices/apiverve_gasprices.dart';

void main() async {
  final client = GaspricesClient('YOUR_API_KEY');

  try {
    final response = await client.execute({
      'country': 'US',
      'area': 'CA',
      'currency': 'USD',
      'unit': 'liter',
      'date': '2024-06-15'
    });

    print('Status: ${response.status}');
    print('Data: ${response.data}');
  } catch (e) {
    print('Error: $e');
  }
}
```

## Response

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

## API Reference

- **API Home:** [Gas Prices API](https://apiverve.com/marketplace/gasprices?utm_source=dart&utm_medium=referral&utm_content=readme)
- **Documentation:** [docs.apiverve.com/ref/gasprices](https://docs.apiverve.com/ref/gasprices?utm_source=dart&utm_medium=referral&utm_content=readme)

## Authentication

All requests require an API key. Get yours at [apiverve.com](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme).

## License

MIT License - see [LICENSE](LICENSE) for details.

---

Built with Dart for [APIVerve](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme)
