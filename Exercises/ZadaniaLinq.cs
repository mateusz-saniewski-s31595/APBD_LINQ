using System.Reflection.Metadata;
using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie:
    /// Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko, Miasto
    /// FROM Studenci
    /// WHERE Miasto = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        // Query syntax
        var query = from s in DaneUczelni.Studenci 
            where s.Miasto.Equals("Warsaw")
                select $"{s.NumerIndeksu}, {s.Imie}, {s.Nazwisko}, {s.Miasto}";
        
        // Przykład typu anonimowego
        var query2 = from s in DaneUczelni.Studenci 
            where s.Miasto.Equals("Warsaw")
            select new {s.NumerIndeksu, s.Imie, s.Nazwisko, s.Miasto};
        
        //Method syntax
        var method = DaneUczelni.Studenci
            .Where(s=>s.Miasto.Equals("Warsaw"))
            .Select(s=>$"{s.NumerIndeksu}, {s.Imie}, {s.Nazwisko}, {s.Miasto}");
        
        return method;
        
        // throw Niezaimplementowano(nameof(Zadanie01_StudenciZWarszawy));
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Studenci;
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        var result = DaneUczelni.Studenci
            .Select(student => $"{student.Email}")
            .ToList();
        
        return result;
        
        // throw Niezaimplementowano(nameof(Zadanie02_AdresyEmailStudentow));
    }

    /// <summary>
    /// Zadanie:
    /// Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko
    /// FROM Studenci
    /// ORDER BY Nazwisko, Imie;
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(student => student.Nazwisko)
            .ThenBy(student => student.Imie)
            .Select(student => $"{student.NumerIndeksu}, {student.Imie} {student.Nazwisko}");
        
        // throw Niezaimplementowano(nameof(Zadanie03_StudenciPosortowani));
    }
    
    /// <summary>
    /// Zadanie:
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    ///
    /// SQL:
    /// SELECT TOP 1 Nazwa, DataStartu
    /// FROM Przedmioty
    /// WHERE Kategoria = 'Analytics';
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var result = DaneUczelni.Przedmioty
            .FirstOrDefault(przedmiot => przedmiot.Kategoria == "Analytics");
        
        var output = result != null
            ? $"{result.Nazwa}, {result.DataStartu}"
            : "Taki przedmiot nie istnieje";
        
        return [output];
        
        // throw Niezaimplementowano(nameof(Zadanie04_PierwszyPrzedmiotAnalityczny));
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Zapisy
    ///     WHERE CzyAktywny = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        bool result = DaneUczelni.Zapisy
            .Exists(zapis => zapis.CzyAktywny == false);

        if (result == true) return ["Tak"];
        else return ["Nie"];

        // throw Niezaimplementowano(nameof(Zadanie05_CzyIstniejeNieaktywneZapisanie));
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Katedra)
    /// THEN 1 ELSE 0 END
    /// FROM Prowadzacy;
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        var numberLecturer = DaneUczelni.Prowadzacy
            .Count();
        var numberDepartment = DaneUczelni.Prowadzacy
            .Select(lecturer => lecturer.Katedra)
            .Count(k => k != null);
        
        if (numberLecturer == numberDepartment) return ["Tak"];
            else return ["Nie"];
        
        // throw Niezaimplementowano(nameof(Zadanie06_CzyWszyscyProwadzacyMajaKatedre));
    }

    /// <summary>
    /// Zadanie:
    /// Policz, ile aktywnych zapisów znajduje się w systemie.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Zapisy
    /// WHERE CzyAktywny = 1;
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        var numberOfActiveEnrolment = DaneUczelni.Zapisy
            .Count(enrolment => enrolment.CzyAktywny == true)
            .ToString();

        return [numberOfActiveEnrolment];
        
        // throw Niezaimplementowano(nameof(Zadanie07_LiczbaAktywnychZapisow));
    }

    /// <summary>
    /// Zadanie:
    /// Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    ///
    /// SQL:
    /// SELECT DISTINCT Miasto
    /// FROM Studenci
    /// ORDER BY Miasto;
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(student => student.Miasto)
            .Distinct()
            .OrderBy(city => city);
        
        // throw Niezaimplementowano(nameof(Zadanie08_UnikalneMiastaStudentow));
    }

    /// <summary>
    /// Zadanie:
    /// Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    ///
    /// SQL:
    /// SELECT TOP 3 DataZapisu, StudentId, PrzedmiotId
    /// FROM Zapisy
    /// ORDER BY DataZapisu DESC;
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(enrolment => enrolment.DataZapisu)
            .Select(enrolment => $"{enrolment.DataZapisu}, {enrolment.StudentId}, {enrolment.PrzedmiotId}")
            .Take(3);
        
        // throw Niezaimplementowano(nameof(Zadanie09_TrzyNajnowszeZapisy));
    }

    /// <summary>
    /// Zadanie:
    /// Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    ///
    /// SQL:
    /// SELECT Nazwa, Kategoria
    /// FROM Przedmioty
    /// ORDER BY Nazwa
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        var pageSize = 2;
        var pageNumber = 2;
        var skip = (pageNumber - 1) * pageSize;

        return DaneUczelni.Przedmioty
            .OrderBy(subject => subject.Nazwa)
            .Skip(skip)
            .Take(pageSize)
            .Select(subject => $"{subject.Nazwa}, {subject.Kategoria}");

        // throw Niezaimplementowano(nameof(Zadanie10_DrugaStronaPrzedmiotow));
    }

    /// <summary>
    /// Zadanie:
    /// Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, z.DataZapisu
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId;
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        throw Niezaimplementowano(nameof(Zadanie11_PolaczStudentowIZapisy));
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, p.Nazwa
    /// FROM Zapisy z
    /// JOIN Studenci s ON s.Id = z.StudentId
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId;
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Join(
                DaneUczelni.Studenci,
                entolment => entolment.StudentId,
                student => student.Id,
                (enrolment, student) => new { enrolment, student }
            )
            .Join(
                DaneUczelni.Przedmioty,
                es => es.enrolment.PrzedmiotId,
                subject => subject.Id,
                (es, subject) => new
                    {
                        es.student.Imie, 
                        es.student.Nazwisko, 
                        subject.Nazwa
                    }
            )
            .Select(x => $"{x.Imie} {x.Nazwisko}, {x.Nazwa}");


        // throw Niezaimplementowano(nameof(Zadanie12_ParyStudentPrzedmiot));
    }

    /// <summary>
    /// Zadanie:
    /// Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    ///
    /// SQL:
    /// SELECT p.Nazwa, COUNT(*)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Przedmioty,
                enrolment => enrolment.PrzedmiotId,
                subject => subject.Id,
                (enrolment, subject) => new {enrolment, subject}
            )
            .GroupBy(es => es.subject.Nazwa)
            .Select(x => new { Nazwa = x.Key, Count = x.Count() })
            .Select(y => $"{y.Nazwa}: {y.Count}");
        
        // throw Niezaimplementowano(nameof(Zadanie13_GrupowanieZapisowWedlugPrzedmiotu));
    }

    /// <summary>
    /// Zadanie:
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    ///
    /// SQL:
    /// SELECT p.Nazwa, AVG(z.OcenaKoncowa)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Przedmioty,
                enrolment => enrolment.PrzedmiotId,
                subject => subject.Id,
                (enrolment, subject) => new {enrolment, subject}
            )
            .Where(es => es.enrolment.OcenaKoncowa != null)
            .GroupBy(es => es.subject.Nazwa)
            .Select(x => new {Nazwa = x.Key, Avg = x.Average(e => e.enrolment.OcenaKoncowa ?? 0.0)})
            .Select(y => $"{y.Nazwa}: {y.Avg:F2}");
        
        // throw Niezaimplementowano(nameof(Zadanie14_SredniaOcenaNaPrzedmiot));
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, COUNT(p.Id)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                prowadzacy => prowadzacy.Id,
                przedmiot => przedmiot.ProwadzacyId,
                (prowadzacy, przedmioty) => new
                {
                    prowadzacy.Imie,
                    prowadzacy.Nazwisko,
                    LiczbaPrzedmiotow = przedmioty.Count()
                })
            .Select(x => $"{x.Imie} {x.Nazwisko} - {x.LiczbaPrzedmiotow}");

        // throw Niezaimplementowano(nameof(Zadanie15_ProwadzacyILiczbaPrzedmiotow));
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, MAX(z.OcenaKoncowa)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY s.Imie, s.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.OcenaKoncowa.HasValue),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student, zapis })
            .GroupBy(sz => new { sz.student.Id, sz.student.Imie, sz.student.Nazwisko })
            .Select(x => new
            {
                x.Key.Imie,
                x.Key.Nazwisko,
                NajwyzszaOcena = x.Max(sz => sz.zapis.OcenaKoncowa)
            })
            .Select(y => $"{y.Imie} {y.Nazwisko} - {y.NajwyzszaOcena}");
        
        // throw Niezaimplementowano(nameof(Zadanie16_NajwyzszaOcenaKazdegoStudenta));
    }

    /// <summary>
    /// Wyzwanie:
    /// Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Imie, s.Nazwisko
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny == true),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new
                {
                    student.Id,
                    student.Imie,
                    student.Nazwisko,
                    zapis
                })
            .GroupBy(sz => new { sz.Id, sz.Imie, sz.Nazwisko })
            .Where(x => x.Count() > 1)
            .Select(x => $"{x.Key.Imie} {x.Key.Nazwisko} - {x.Count()}");
        
        // throw Niezaimplementowano(nameof(Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem));
    }

    /// <summary>
    /// Wyzwanie:
    /// Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    ///
    /// SQL:
    /// SELECT p.Nazwa
    /// FROM Przedmioty p
    /// JOIN Zapisy z ON p.Id = z.PrzedmiotId
    /// WHERE MONTH(p.DataStartu) = 4 AND YEAR(p.DataStartu) = 2026
    /// GROUP BY p.Nazwa
    /// HAVING SUM(CASE WHEN z.OcenaKoncowa IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(przedmiot => przedmiot.DataStartu.Month == 4 && przedmiot.DataStartu.Year == 2026)
            .Join(
                DaneUczelni.Zapisy,
                przedmiot => przedmiot.Id,
                zapis => zapis.PrzedmiotId,
                (przedmiot, zapis) => new { przedmiot, zapis })
            .GroupBy(pz => pz.przedmiot.Nazwa)
            .Where(x => x.All(y => !y.zapis.OcenaKoncowa.HasValue))
            .Select(x => x.Key);

        //throw Niezaimplementowano(nameof(Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych));
    }

    /// <summary>
    /// Wyzwanie:
    /// Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, AVG(z.OcenaKoncowa)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// LEFT JOIN Zapisy z ON z.PrzedmiotId = p.Id
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                prowadzacy => prowadzacy.Id,
                przedmiot => przedmiot.ProwadzacyId,
                (prowadzacy, przedmiot) => new { prowadzacy, przedmiot })
            .SelectMany(
                pp => pp.przedmiot,
                (pp, przedmiot) => new { pp.prowadzacy, przedmiot })
            .GroupJoin(
                DaneUczelni.Zapisy.Where(zapis => zapis.OcenaKoncowa.HasValue),
                pp => pp.przedmiot.Id,
                zapis => zapis.PrzedmiotId,
                (pp, zapis) => new { pp.prowadzacy, zapis })
            .GroupBy(pp => new { pp.prowadzacy.Id, pp.prowadzacy.Imie, pp.prowadzacy.Nazwisko })
            .Select(x => new
            {
                x.Key.Imie,
                x.Key.Nazwisko,
                SredniaOcen = x.SelectMany(y => y.zapis)
                    .Where(zapis => zapis.OcenaKoncowa.HasValue)
                    .Average(zapis => zapis.OcenaKoncowa ?? 0.0)
            })
            .Select(z => $"{z.Imie} {z.Nazwisko} - {z.SredniaOcen:F2}");

        // throw Niezaimplementowano(nameof(Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach));
    }

    /// <summary>
    /// Wyzwanie:
    /// Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
    /// Posortuj wynik malejąco po liczbie aktywnych zapisów.
    ///
    /// SQL:
    /// SELECT s.Miasto, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Miasto
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny == true),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student.Miasto, zapis})
            .GroupBy(sz => sz.Miasto)
            .OrderByDescending(x => x.Count())
            .Select(x => $"{x.Key} - {x.Count()}");
        
        // throw Niezaimplementowano(nameof(Wyzwanie04_MiastaILiczbaAktywnychZapisow));
    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
