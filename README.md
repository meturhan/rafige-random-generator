# RaFiGe — Random File Generator (Console)

**Author:** M. Emre TURHAN (meturhan@hotmail.com)  
**Year:** ~2008–2009  
**Language:** C# (.NET 2.0)  
**Platform:** Console Application

## Overview

RaFiGe (**Ra**ndom **Fi**le **Ge**nerator) is a C# console application that generates structured binary data files from a format specification. It reads a text-based format definition, parses field descriptions (name, type, size, range, pattern), and generates random binary records with fixed-width fields for direct-access file operations.

This is the C# counterpart of the [dosya-1-generator](https://github.com/meturhan/dosya-1-generator) (C++ version).

## How It Works

### Command-Line Usage
```
RaFiGe.exe <format_file> <data_file> <record_count>
```

| Argument | Description |
|----------|-------------|
| `format_file` | Path to the format specification text file |
| `data_file` | Path for the output binary data file |
| `record_count` | Number of records to generate |

### Format Specification

CSV-like format file where each line defines a field:
```
Gamer,String,10,4-6,"******"
Score,Integer,5,10000-1000000
Date,String,10,"2008****##"
```

Each field:
| Column | Example | Description |
|--------|---------|-------------|
| Name | `Gamer` | Field name |
| Type | `String` / `Integer` | Data type |
| Size | `10` | Byte size in the record |
| Range | `4-6` | Min-max string length or integer range |
| Pattern | `"******"` | Format pattern: `*` = alphanumeric, `#` = digit, literal = fixed |

### Generation Algorithm

For each record to generate, the program iterates through each field in the format matrix:

#### String Fields
1. Parse the range `"4-6"` to get min and max string length
2. Generate a random string using `Random_String.olustur()` based on the pattern:
   - `*` → Random alphanumeric character (0-9, a-z, A-Z)
   - `#` → Random digit (0-9)
   - Any other character → used as-is (fixed)
3. Truncate or pad the string to match the `Size` field (spaces for padding)
4. Convert the string to a byte array via `Array.ConvertAll<char, byte>`
5. Write the byte array to the file stream

#### Integer Fields
1. Parse the range to get min and max values
2. Generate a random integer using `Random.Next(mn, mx+1)`
3. Use unsafe pointers to reinterpret the integer as a byte array:
   - Cast `&randomSayi` to `void*`, then to `byte*`
   - Copy `sizeof(int)` bytes manually into a byte array
   - Pad remaining space with zeros
4. Write the byte array to the file stream

### Unsafe Code Note

Integer field writing uses C# unsafe code to convert an `int` to raw bytes without using `BitConverter`:
```csharp
void* iptr = &randomSayi;
byte* bP = (byte*)iptr;
for (int p = 0; p < boyut - intFark; p++)
{
    b[p] = (byte)(*bP);
    bP++;
}
```

This requires the `/unsafe` compiler flag.

## Key Classes

### Format_Oku (`Format_Oku.cs`)
Reads and parses the format specification file.

**Method:** `oku(string dosya_adi)` → `string[,]`
- Counts lines in the file
- Creates a `[lineCount, 5]` matrix
- Splits each line by commas and populates the matrix
- Strips quotation marks from the pattern field

### Random_String (`Random_String.cs`)
Generates random strings based on format patterns.

**Method:** `olustur(string tm, int mn, int mx)` → `string`
- Takes a theme/pattern string and length bounds
- Replaces `*` with random alphanumeric characters
- Replaces `#` with random digits
- Keeps literal characters as-is
- Truncates to random length within bounds

**Helper methods:**
- `alfanumerik()` → Random `char`: digit (0-9), lowercase (a-z), or uppercase (A-Z)
- `numerik()` → Random digit `char` (0-9)

### Program (`Program.cs`)
Main entry point orchestrating the generation:
1. Creates `Format_Oku` and `Random_String` instances
2. Opens the format file and data file
3. Loops through the requested number of records
4. For each record, loops through all fields generating and writing data
5. String fields get space-padded, integer fields use pointer-based byte extraction

## Example

```
RaFiGe.exe format_file.txt data_file.dat 10
```

Generates 10 records in `data_file.dat`, where each record has:
- Gamer: 10-byte string (random alphanumeric, 4-6 chars + spaces)
- Score: 5-byte integer (4-byte int + 1 padding byte, range 10000-1000000)
- Date: 10-byte string (format: "2008" + 2 random digits + 2 random alphanumeric + spaces)

Record size = 10 + 5 + 10 = **25 bytes**. File size = 10 × 25 = **250 bytes**.

## How to Build

Open `RaFiGe.sln` in Visual Studio 2005/2008 or later. Enable unsafe code: Project Properties → Build → Allow unsafe code. Target framework: .NET 2.0.

## See Also

- [dosya-1-generator](https://github.com/meturhan/dosya-1-generator) — C++ equivalent of this generator
- [fivi-file-viewer](https://github.com/meturhan/fivi-file-viewer) — File viewer that uses this project's `Format_Oku` class
- [dosya-oku-reader](https://github.com/meturhan/dosya-oku-reader) — C++ file reader
