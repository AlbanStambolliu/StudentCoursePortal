# Student Course Portal

Aplikacion ASP.NET Core MVC për seminaret. Të dhënat e lëndëve janë shembull dhe nuk përdoret bazë të dhënash.

## Cilën degë të shkarkoni

| Qëllimi | Dega | ZIP |
|---|---|---|
| **Të FILLONI Kapitullin 3** | `chapter-02` | [chapter-02.zip](https://github.com/AlbanStambolliu/StudentCoursePortal/archive/refs/heads/chapter-02.zip) |
| Zgjidhja e Kapitullit 3 | `chapter-03` | [chapter-03.zip](https://github.com/AlbanStambolliu/StudentCoursePortal/archive/refs/heads/chapter-03.zip) |
| **Të FILLONI Temën IV** (njësoj si `chapter-03`) | `tema-04-start` | [tema-04-start.zip](https://github.com/AlbanStambolliu/StudentCoursePortal/archive/refs/heads/tema-04-start.zip) |
| **Kontroll PAS Temës IV** | `tema-04-complete` | [tema-04-complete.zip](https://github.com/AlbanStambolliu/StudentCoursePortal/archive/refs/heads/tema-04-complete.zip) |
| **Të FILLONI Temën V** | `tema-05-start` | [tema-05-start.zip](https://github.com/AlbanStambolliu/StudentCoursePortal/archive/refs/heads/tema-05-start.zip) |
| **Kontroll PAS Temës V** | `tema-05-complete` | [tema-05-complete.zip](https://github.com/AlbanStambolliu/StudentCoursePortal/archive/refs/heads/tema-05-complete.zip) |
| Versioni më i fundit | `main` | [main.zip](https://github.com/AlbanStambolliu/StudentCoursePortal/archive/refs/heads/main.zip) |

## Shkarkimi

1. Në GitHub, zgjidhni degën nga menyja e degëve (lart majtas te lista e skedarëve).
2. Klikoni **Code > Download ZIP**.
3. Ekstraktojeni (**Extract All**) në një **dosje të re** e bosh. Mos e mbishkruani punën tuaj dhe mos e hapni projektin nga brenda ZIP-it.

## Parakushtet

- .NET 10 SDK
- Visual Studio 2026 me workload-in **ASP.NET and web development**, ose vetëm terminali me `dotnet`
- Shfletues me JavaScript të aktivizuar

## Nisja

**Visual Studio:** hapni `StudentCoursePortal.slnx` dhe shtypni **F5**.

**Terminal** (nga dosja që përmban `StudentCoursePortal.slnx`):

```
dotnet build StudentCoursePortal.slnx
dotnet run --project StudentCoursePortal --launch-profile http
```

Hapni http://localhost:5222/Courses. Ndaleni me **Ctrl+C**.

## Rezultatet e pritshme

- **`chapter-02`:** katalogu i lëndëve, ende pa faqen e detajeve.
- **`chapter-03` / `tema-04-start`:** katalogu lidhet me faqen e detajeve të çdo lënde. Një lëndë që nuk ekziston (p.sh. `/Courses/Details/999`) kthen **404**.
- **`tema-04-complete` / `tema-05-start`:**
  - te `/Courses` ka 6 lëndë me gjithsej 32 kredite;
  - lënda zgjidhet nga lista sipas kodit dhe titullit (formati `Kodi - Titulli`);
  - kur zgjidhni një lëndë nga lista, shfaqen kreditet e saj;
  - butoni **Hap lëndën** hap faqen e detajeve;
  - te detajet, butoni **Shfaq shpjegimin** / **Fshih shpjegimin** shfaq ose fsheh panelin e krediteve.
  - kërkimi filtron lëndët sipas kodit ose titullit. Butoni **Pastro** rikthen listën e plotë.
- **`tema-05-complete` / `main`** përfshin edhe trajtimin e gabimeve dhe ndihmën.
  - Hapni `/Courses/Details/0` për gabimin 400 dhe `/Courses/Details/99` për gabimin 404.
  - Zgjidhni **Ndihmë** për të parë udhëzimet nga skedari `help.txt`.
