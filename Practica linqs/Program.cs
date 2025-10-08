LinqQueries queries = new LinqQueries();
// aqui muestra toda la coleccion
//PrintValues(queries.TodaLaColeccion());//llama el metodo de la clase linqueries la lee y la presenta en el formato de el metodo printvalues

//libros despues del 2000
//PrintValues(queries.LibrosDespuesde2000());

//estos son los libros que tienen mas de 250 pag y que tienen en el titulo tiene in action
//PrintValues(queries.Librosconmas250pagconpalabrasInAction());

//todos los libros tienen status
//Console.WriteLine($" Todos los libros tienen Status? - {queries.Todoloslibrostienenstatus()}");

//si algun libro fue publicado en 2005
//Console.WriteLine($" algun libro fue publicado en 2005? - {queries.Sialgunlibrofuepublicadoen2005()}");

//si hay libros de python
//PrintValues(queries.LibrosdePython());

//si hay libros de java que lo ordene en orden ascendente
//PrintValues(queries.Librosdejavanombreascendente());

// libros que tienen mas de 450 paginas ordenadas por cantidad de paginas
//PrintValues(queries.Librosdemasde450pagordenadorpprnumpagdesc());

//tres libros de java mas publicados recientemente
//PrintValues(queries.tresprimeroslibrosodernadosporfecha());

//tercer y cuarto libro de mas de 400 pags
//PrintValues(queries.tercerycuartolibrodemas400pags());

//tres primeros libros filtrados con select
//PrintValues(queries.tresprimeroslibrosdelacoleccion());

//-------------------------------------------------------------------------------------parte2
//cantidad de libros entre 200 a 500 paginas
//Console.WriteLine($"cantidad de libros entre 200 a 500 paginas. {queries.Cantidaddelibroentre200y500pag()}");


//fecha de publicacion mas antigua
//Console.WriteLine($"la fecha de publicacion menor: {queries.fechadepublicacionmenor()}");

//numero de paginas del libro que tiene mas paginas
//Console.WriteLine($"el libro con mayor paginas tiene: {queries.numerodelpaginasmayor()} paginas.");

//libro con menor numero de paginas
//var lbrmenorpag = queries.libroconmenornumerodepaginas();
//Console.WriteLine($"el libro : {lbrmenorpag.Title} - {lbrmenorpag.PageCount} paginas.");

//libro con la fecha de publicacion mas reciente
//var lbrfechapubrec = queries.fechadepublicacionmayor();
//Console.WriteLine($"el libro : {lbrfechapubrec.Title} - {lbrfechapubrec.PublishedDate.ToShortDateString()}");

//libro con menor numero de paginas
//var lbrmenorpag = queries.libroconmenornumerodepaginas();
//Console.WriteLine($"el libro : {lbrmenorpag.Title} - {lbrmenorpag.PageCount} paginas.");

//suma de paginas de libros entre 0 a 500 
//Console.WriteLine($"suma total de paginas: {queries.sumadepaginas()}");

//libros publicados despues del 2015
//Console.WriteLine(queries.librosdespuesdel2015concatenados());

// el promedio de los caracteres de los titulos de los libros
//Console.WriteLine($"promedio de caracteres de los libros {queries.promediocaracterestitulo()}");

// libros publicados a partir de 2000 agrupados por año
//ImprimirGrupo(queries.librosdespuesdel2000agrupadosporaño());

//diccionario de libros agrupados por primera letra del titulo
//var diccionariolookup = queries.diccionariosdelibrosporletra();
//PrintDictionary(diccionariolookup, 'A');

//libros filtrados con la clausala join
PrintValues(queries.librosdespuesdel2005conmasde500pag());

//crea un void para la funcion de los libros de programacion
void PrintValues(IEnumerable< Book> listadelibros)
{
    Console.WriteLine("{0, -60} {1, 15} {2, 15}\n", "Titulo", "N.Paginas", "Fecha publicacion");
    foreach (var item in listadelibros)
    {
        Console.WriteLine("{0, -60} {1, 15} {2, 15}", item.Title, item.PageCount, item.PublishedDate.ToShortDateString());
    }
}

void ImprimirGrupo(IEnumerable<IGrouping<int,Book>> ListadeLibros)
{
    foreach (var grupo in ListadeLibros)
    {
        Console.WriteLine("");
        Console.WriteLine($"Grupo: {grupo.Key}");
        Console.WriteLine("{0,-60} {1, 15} {2, 15}\n", "Titulo", "N. Paginas", "Fecha publicacion");
        foreach (var item in grupo)
        {
            Console.WriteLine("{0,-60} {1, 15} {2, 15}", item.Title, item.PageCount, item.PublishedDate.Date.ToShortDateString());
        }
    }
}

void PrintDictionary(ILookup<char, Book> bookList, char letter)
{
	Console.WriteLine("{0,-60} {1, 15} {2, 15}\n", "Titulo", "N. Paginas", "Fecha publicacion");
	foreach (var item in bookList[letter])
	{
        	Console.WriteLine("{0,-60} {1, 15} {2, 15}",item.Title,item.PageCount,item.PublishedDate.Date.ToShortDateString()); 
	}

}