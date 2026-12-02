using System;
using System.ComponentModel;
using Purupuru.ThreeLayer.Common;
using Purupuru.ThreeLayer.Data.Customers;

namespace Purupuru.ThreeLayer.Data
{
    /// <summary>
    /// The one place that decides which implementation a screen gets.
    /// Screens never write "new CustomerDataModule(...)": they ask here and receive an interface.
    /// </summary>
    public static class DataModules
    {
        public static ICustomerData CreateCustomerData(AppSettings settings, IContainer owner)
        {
            ICustomerData module;
            if (string.Equals(settings.Provider, "SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                module = new CustomerDataModule(settings.ConnectionString);
            }
            else
            {
                module = new CustomerDataFake();
            }

            // If the implementation is a Component, let the form's container own its lifetime.
            var component = module as IComponent;
            if (component != null && owner != null)
            {
                owner.Add(component);
            }

            return module;
        }
    }
}
