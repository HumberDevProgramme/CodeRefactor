using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CodeRefactor
{
    /// <summary>
    /// Renamed the class name from ProductClass to Product
    /// Changed the Product class into Record because we don't want to change the object values after the initialization i.e. immutable.
    /// Changed the names of the record members using Pascal case like name -> Name.
    /// Used the init and get properties.
    /// Change price to decimal
    ///Removed the Product constructor as it is no longer needed.
    /// </summary>
    public record Product
    {
        public required string Name { get; init; }
        public required string Type { get; init; }
        public decimal Price { get; init; }
        public required int Quantity { get; init; }
    }
}
