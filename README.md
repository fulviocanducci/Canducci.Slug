# Canducci.Slug

[![NuGet](https://img.shields.io/nuget/v/Canducci.Slug.svg?style=plastic&label=version)](https://www.nuget.org/packages/Canducci.Slug/)
[![NuGet](https://img.shields.io/nuget/dt/Canducci.Slug.svg)](https://www.nuget.org/packages/Canducci.Slug/)
[![.NET Core](https://github.com/fulviocanducci/Canducci.Slug/actions/workflows/dotnet-core.yml/badge.svg)](https://github.com/fulviocanducci/Canducci.Slug/actions/workflows/dotnet-core.yml) 
[![Coverage Status](https://coveralls.io/repos/github/fulviocanducci/Canducci.Slug/badge.svg?branch=master)](https://coveralls.io/github/fulviocanducci/Canducci.Slug?branch=master)

### Package Installation (NUGET)

```Csharp
PM> Install-Package Canducci.Slug
```

### How to use?

Declare o namespace `using Canducci.Slug;`

#### Example unlimited text example 

```csharp
string textSlug = "product source main".ToSlug();
// product-source-main
```

#### Example with a maximum length

```csharp
string textSlug = "product source main".ToSlug(15);
// product-source
```

The maximum length counts all characters in the result, including hyphens. The method keeps
complete words when possible. If the first word is longer than the limit, it is cut to fit.
A length of `0` means no limit; a negative length throws `ArgumentOutOfRangeException`.

### Behavior

- Converts text to lowercase invariantly and removes combining accent marks (for example,
  `Fúlvio Cezar Canducci Dias` becomes `fulvio-cezar-canducci-dias`).
- Converts whitespace, punctuation and symbols into separators, then collapses repeated
  separators into a single hyphen and removes leading or trailing hyphens.
- Preserves letters and decimal digits from non-Latin scripts. For example, Cyrillic and
  Japanese text remain in the slug rather than being romanized.
- Transliterates a limited set of special Latin letters and ligatures, including `æ`, `œ`,
  `ß`, `ø` and `ł`.
- Returns an empty string for `null`, empty or whitespace-only input, and input containing
  only punctuation or symbols.

### Limitations and notes

This library performs accent removal and a small set of explicit character mappings; it is not
an exhaustive transliteration or romanization library. Transliteration rules vary by language,
and this library does not convert every writing system into Latin characters. For example,
`Привет` remains `привет`, and `東京` remains `東京`. Slugs can therefore contain Unicode,
which may be unsuitable for systems that require ASCII-only URLs.

Special characters that are not explicitly mapped are treated as separators. The library does
not translate words, guarantee language-specific spelling, or ensure that generated slugs are
unique; applications that need unique URLs should add their own identifier or collision handling.

The package targets .NET Framework 4.6.1 and .NET Standard 2.0/2.1. .NET Core applications
can consume the .NET Standard targets; no dependency injection or runtime setup is required.
