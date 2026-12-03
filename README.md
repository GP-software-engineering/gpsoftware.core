# GPSoftware.Core

# GPSoftware.Core

![NuGet Version](https://img.shields.io/nuget/v/GPSoftware.Core)
![Target Framework](https://img.shields.io/badge/.NET-10.0%20%7C%208.0%20%7C%206.0%20%7C%20Standard%202.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![License](https://img.shields.io/github/license/GP-software-engineering/gpsoftware.core)

A lightweight, versatile, high-performance .NET library providing essential utilities and extension methods.

Built with **cross-compatibility** in mind, it supports modern .NET runtimes (fully optimized for **.NET 10**) while remaining fully functional for legacy systems.

### Key Features

* **🌍 Localization & Finance:** Advanced `Currency` management with culture-aware formatting.
* **✅ Validation:** Specialized attributes for international Social Security Numbers (IT, CH, AT, FR).
* **📅 Date & Time:** Modern extensions for `DateOnly` and `DateTime` (optimized for .NET 6+).
* **🛠 Utility Extensions:** Optimized methods for string manipulation, collection handling, and data processing.

---

## 🛠 Compatibility & Support

The library targets **.NET 10** and **.NET Standard 2.0**, ensuring it can be used across the entire .NET ecosystem:

* **Modern .NET**: Fully optimized for **.NET 10.0 (LTS)**, .NET 8.0, and .NET 6.0.
* **Legacy .NET Framework**: Compatible with **.NET Framework 4.6.2 and above** via .NET Standard 2.0.
* **Cross-Platform**: Works seamlessly on Windows, Linux, and macOS.

> [!NOTE]
> While the library is compatible with .NET Standard 2.0, some specific features (like `DateOnly` extensions) are optimized for the runtimes that natively support them.


### Quick Examples

```csharp
using GPSoftware.Core.Extensions;

// --- Culture-aware Currency (v3.4.0 feature)
var price = new Currency(1250.50m);
string formatted = price.ToString(new CultureInfo("it-IT")); // "1.250,50 €"


// --- International SSN Validation
[SocialSecurityNumber(Country.Italy)]
public string MyTaxCode { get; set; }


// --- International SSN Validation
string ssnCode = "CRTGPR68H21G839X";
bool isValid = SocialSecurityValidator.Validate(ssnCode, Country.Italy);
if (!isValid)
{
    throw new Exception("Invalid Italian Fiscal code");
}


// --- Quickly check strings for multiple conditions
string? myData = "  ";
if (myData.IsNotNullOrWhiteSpace()) 
{
    // Do something
}


// --- Fluent conversions with fallback values
string input = "123";
int result = input.ToInt(defaultValue: 0);


// --- Slug generation for URLs
string title = "Hello World! This is a Test";
string slug = title.ToSlug(); // "hello-world-this-is-a-test"


// --- Collection & Mapping Helpers
var items = new List<string> { "A", "B", "C" };
var item = items.GetElementAtOrDefault(5); // Returns null instead of throwing exception
var batches = items.Chunk(2); // Splitting into smaller chunks of 2
```

## 🔎 Flat search

Mark the properties that a free-text search must cover with `[FlatSearchAllowed]`, then apply the filter with
`ApplyFlatSearch`:

```csharp
using GPSoftware.Core.Linq;

public class Member {
    [FlatSearchAllowed] public string Name { get; set; }
    [FlatSearchAllowed] public int RegistrationNumber { get; set; }
    [FlatSearchAllowed] public decimal? Balance { get; set; }
}

// Name contains "42"  OR  RegistrationNumber == 42  OR  Balance == 42
IQueryable<Member> filtered = members.ApplyFlatSearch("42");
```

| Property type | Match rule |
| :--- | :--- |
| `string` | case-insensitive `Contains` (`"rossi"` finds `"Mario Rossi"`) |
| `byte`, `sbyte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `float`, `double`, `decimal` and their `Nullable<T>` forms | **exact equality** with the term parsed as that type. The term is parsed with the current culture and then with the invariant culture, so both `1250.50` and `1250,50` find `1250.50` |
| any other type (dates, booleans, enums, …) | ignored — marking them is harmless and never breaks the query |

The candidates are combined with `OR`, and the whole filter is built with expression trees, so EF Core
translates it to SQL (no client-side evaluation). A term that cannot match any searchable property returns
**no rows** instead of the unfiltered query. Partial matching on numbers is intentionally not supported,
because it would require a `ToString()` call that EF Core cannot translate on every provider.

## How to install

Install the package from [NuGet](https://www.nuget.org/) or from the `Package Manager Console` :

```powershell
PM> Install-Package GPSoftware.Core
```

## Disclaimer

This library has been developed initialy for a personal project of mine which suits my use case.
It provides a simple way to do useful software development stuff.

We **do not** take responsability if you use/deploy this in a production environment.

