using System;
using System.Collections.Generic;
using Common.Extensions;

namespace BusinessEntities
{
    public class Product : IdObject
    {
        private readonly List<string> _tags = new List<string>();

        public string Name { get; private set; }
        public string Description { get; private set; }
        public string Category { get; private set; }
        public decimal Price { get; private set; }
        public IEnumerable<string> Tags { get => _tags; private set => _tags.Initialize(value); }

        public void SetName(string name)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("Name was not provided.");
            Name = name;
        }

        public void SetDescription(string description)
        {
            Description = description;
        }

        public void SetCategory(string category)
        {
            Category = category;
        }

        public void SetPrice(decimal price)
        {
            Price = price;
        }

        public void SetTags(IEnumerable<string> tags)
        {
            _tags.Initialize(tags);
        }
    }
}
