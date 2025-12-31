// Does this Book class follow SRP?  
/*
using System.Data.Common;

class Book {
 
    function getTitle() {
        return "A Great Book";
    }
 
    function getAuthor() {
        return "John Doe";
    }
 
    function turnPage() {
        // pointer to next page
    }
 
    function getCurrentPage() {
        return "current page content";
    }
 
    function getLocation() {
        // returns the position in the library
        // ie. shelf number & room number
    }
}

interface Printer {
 
    function printPage($page);
}
 
class PlainTextPrinter implements Printer {
 
    function printPage($page) {
        echo $page;
    }
 
}
 
class HtmlPrinter implements Printer {
 
    function printPage($page) {
        echo '<div style="single-page">' . $page . '</div>';
    }
}

*/

/* => Answer: The Book Class does not follow the SRP because 

 1. Book class contains getLocation and save which does not related to Books it should be comming from Library class.

*/

// Updated Code 

public class Book {
 
    public getTitle() {
        return "A Great Book";
    }
 
    public getAuthor() {
        return "John Doe";
    }
 
    public turnPage() {
        // pointer to next page
    }
 
    public getCurrentPage() {
        return "current page content";
    }
}


// Library Class 
public class LibraryService
{
    public getLocation(Book book) {
        // returns Location of the Book
    }
}

class HtmlPrinter implements Printer {
 
    function printPage($page) {
        echo '<div style="single-page">' . $page . '</div>';
    }
}