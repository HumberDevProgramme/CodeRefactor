using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CodeRefactor
{
    /// <summary>
    /// Rename the class name from ProductClass to Product
    /// Change the Product class into Record because we don't want to change the object values after the initialization.
    /// Change the names of the record members using Pascal case like name -> Name.
    /// Used the init and get properties.
    /// </summary>
    public record Product
    {
        public required string Name { get; init; }
        public required string Type { get; init; }
        public double Price { get; set; }
        public required int Quantity { get; init; }
    }
}
