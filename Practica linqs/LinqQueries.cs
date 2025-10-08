using System.Reflection;

public class LinqQueries
{
    private List<Book> libroscollection = new List<Book>();
    public LinqQueries()
    {
        using (StreamReader reader = new StreamReader("books.json"))
        {
            //lee todo el archiv json
            string json = reader.ReadToEnd();
            //serealiza el texto completo
            this.libroscollection = System.Text.Json.JsonSerializer.Deserialize<List<Book>>(json, new System.Text.Json.JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
        }
    }

    //metodo que devolvera toda la info de los libros 
    public IEnumerable<Book> TodaLaColeccion()
    {
        return libroscollection;
    }

    public IEnumerable<Book> LibrosDespuesde2000()
    {
        //extension method
        //return libroscollection.Where(p => p.PublishedDate.Year > 2000);

        //query expresion
        return from l in libroscollection where l.PublishedDate.Year > 2000 select l;
    }

    public IEnumerable<Book> Librosconmas250pagconpalabrasInAction()
    {
        //extesion method
        //return libroscollection.Where(p => p.PageCount > 250 && p.Title.Contains("in Action"));

        //query expression
        return from l in libroscollection where l.PageCount > 250 && l.Title.Contains("in Action") select l;
    }

    //all y any devuelve booleanos
    public bool Todoloslibrostienenstatus()
    {
        return libroscollection.All(p => p.Status != string.Empty);
    }

    public bool Sialgunlibrofuepublicadoen2005()
    {
        return libroscollection.Any(p => p.PublishedDate.Year == 2005);
    }

    public IEnumerable<Book> LibrosdePython()
    {
        return libroscollection.Where(p => p.Categories.Contains("Python"));
    }

    public IEnumerable<Book> Librosdejavanombreascendente()
    {
        return libroscollection.Where(p => p.Categories.Contains("Java")).OrderBy(p => p.Title);
    }

    public IEnumerable<Book> Librosdemasde450pagordenadorpprnumpagdesc()
    {
        return libroscollection.Where(p => p.PageCount > 450).OrderByDescending(p => p.PageCount);
    }

    public IEnumerable<Book> tresprimeroslibrosodernadosporfecha()
    {
        return libroscollection
        .Where(p => p.Categories.Contains("Java"))
        .OrderByDescending(p => p.PublishedDate)
        .Take(3);
    }

    public IEnumerable<Book> tercerycuartolibrodemas400pags()
    {
        return libroscollection
        .Where(p => p.PageCount > 400)
        .Take(4)
        .Skip(2);
    }

    public IEnumerable<Book> tresprimeroslibrosdelacoleccion()
    {
        return libroscollection.Take(3)
        .Select(p => new Book() { Title = p.Title, PageCount = p.PageCount });
    }

    //-----------------------------------------------------------------------------------parte 2
    // diferencias entre count y longcount: count soporta 32 bits mientras que longcount soporta 64 bits
    public long Cantidaddelibroentre200y500pag()
    {
        return libroscollection.LongCount(p => p.PageCount >= 200 && p.PageCount <= 500);
    }

    public DateTime fechadepublicacionmenor()
    {
        return libroscollection.Min(p => p.PublishedDate);
    }

    public int numerodelpaginasmayor()
    {
        return libroscollection.Max(p => p.PageCount);
    }

    public Book libroconmenornumerodepaginas()
    {
        return libroscollection.Where(p => p.PageCount > 0).MinBy(p => p.PageCount);
    }

    public Book fechadepublicacionmayor()
    {
        return libroscollection.MaxBy(p => p.PublishedDate);
    }

    public int sumadepaginas()
    {
        return libroscollection.Where(p => p.PageCount >= 0 && p.PageCount <= 500).Sum(p => p.PageCount);
    }

    public string librosdespuesdel2015concatenados()
    {
        return libroscollection
        .Where(p => p.PublishedDate.Year > 2015)
        .Aggregate("", (tituloslibros, next) =>
        {
            if (tituloslibros != string.Empty)
            {
                tituloslibros += " - " + next.Title;
            }
            else
            {
                tituloslibros += next.Title;
            }
            return tituloslibros;
        });
    }

    public double promediocaracterestitulo()
    {
        return libroscollection.Average(p => p.Title.Length);
    }

    public IEnumerable<IGrouping<int, Book>> librosdespuesdel2000agrupadosporaño()
    {
        return libroscollection.Where(p => p.PublishedDate.Year >= 2000).GroupBy(p => p.PublishedDate.Year);
    }

    public ILookup<char, Book> diccionariosdelibrosporletra()
    {
        return libroscollection.ToLookup(p => p.Title[0], p => p);
    }

    public IEnumerable<Book> librosdespuesdel2005conmasde500pag()
    {
        var librosdespues2005 = libroscollection.Where(p => p.PublishedDate.Year > 2005);

        var librosconmasde500pags = libroscollection.Where(p => p.PageCount > 500);
        return librosdespues2005;

        //return librosdespues2005.Join(librosconmasde500pags, p=> p.Title, x=> x.Title, (p,x) => p);
    }
}