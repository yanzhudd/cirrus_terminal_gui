public class VMCommandExample
{
    public static CommandGroup BuildCommandTree()
    {
        return new CommandGroup
        {
            Name = "vm",
            ShortSummary = "Manage Linux or Windows virtual machines.",
            Commands = new List<Command>
            {
                new Command
                {
                    Name = "create",
                    ShortSummary = "Create a virtual machine. Please note some properties can be set only during virtual machine creation.",
                    Parameters = new List<Parameter>
                    {
                        new Parameter<string>
                        {
                            Name = "name",
                            Aliases = new List<string> { "--name", "-n" },
                            ShortSummary = "The name of the virtual machine.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "resourceGroup",
                            Aliases = new List<string> { "--resource-group", "-g" },
                            ShortSummary = "Name of resource group.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "location",
                            Aliases = new List<string> { "--location" },
                            ShortSummary = "Resource location.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "extendedLocation",
                            Aliases = new List<string> { "--extended-location" },
                            ShortSummary = "The extended location of the Virtual Machine.",
                        },
                        new Parameter<string>
                        {
                            Name = "plan",
                            Aliases = new List<string> { "--plan" },
                            ShortSummary = "Specify information about the marketplace image used to create the virtual machine.",
                            LongSummary = "Specify information about the marketplace image used to create the virtual machine. This element is only used for marketplace images. Before you can use a marketplace image from an API, you must enable the image for programmatic use.  In the Azure portal, find the marketplace image that you want to use and then click **Want to deploy programmatically, Get Started ->**. Enter any required information and then click **Save**.",
                        },
                        new Parameter<string>
                        {
                            Name = "zonePlacementPolicy",
                            Aliases = new List<string> { "--zone-placement-policy" },
                            ShortSummary = "Specify the policy for virtual machine's placement in availability zone.",
                            LongSummary = "Specify the policy for virtual machine's placement in availability zone. Possible values are: **Any** - An availability zone will be automatically picked by system as part of virtual machine creation.",
                            AllowedValues = new List<string> { "Any", "Auto" }
                        },
                    }
                },
                new Command
                {
                    Name = "delete",
                    ShortSummary = "Delete operation to delete a virtual machine.",
                    Parameters = new List<Parameter>
                    {
                        new Parameter<string>
                        {
                            Name = "name",
                            Aliases = new List<string> { "--name", "-n" },
                            ShortSummary = "The name of the virtual machine.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "resourceGroup",
                            Aliases = new List<string> { "--resource-group", "-g" },
                            ShortSummary = "Name of resource group.",
                            IsRequired = true,
                        },
                    }
                },
                new Command
                {
                    Name = "update",
                    ShortSummary = "Update a virtual machine. Please note some properties can be set only during virtual machine creation.",
                    Parameters = new List<Parameter>
                    {
                        new Parameter<string>
                        {
                            Name = "name",
                            Aliases = new List<string> { "--name", "-n" },
                            ShortSummary = "The name of the virtual machine.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "resourceGroup",
                            Aliases = new List<string> { "--resource-group", "-g" },
                            ShortSummary = "Name of resource group.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "location",
                            Aliases = new List<string> { "--location" },
                            ShortSummary = "Resource location.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "extendedLocation",
                            Aliases = new List<string> { "--extended-location" },
                            ShortSummary = "The extended location of the Virtual Machine.",
                        },
                        new Parameter<string>
                        {
                            Name = "zonePlacementPolicy",
                            Aliases = new List<string> { "--zone-placement-policy" },
                            ShortSummary = "Specify the policy for virtual machine's placement in availability zone.",
                            LongSummary = "Specify the policy for virtual machine's placement in availability zone. Possible values are: **Any** - An availability zone will be automatically picked by system as part of virtual machine creation.",
                            AllowedValues = new List<string> { "Any", "Auto" }
                        },
                    }
                },
                new Command
                {
                    Name = "show",
                    ShortSummary = "Get information about the model view or the instance view of a virtual machine.",
                    Parameters = new List<Parameter>
                    {
                        new Parameter<string>
                        {
                            Name = "name",
                            Aliases = new List<string> { "--name", "-n" },
                            ShortSummary = "The name of the virtual machine.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "resourceGroup",
                            Aliases = new List<string> { "--resource-group", "-g" },
                            ShortSummary = "Name of resource group.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "expand",
                            Aliases = new List<string> { "--expand" },
                            ShortSummary = "The expand expression to apply on the operation.",
                            LongSummary = "The expand expression to apply on the operation. 'InstanceView' retrieves a snapshot of the runtime properties of the virtual machine that is managed by the platform and can change outside of control plane operations. 'UserData' retrieves the UserData property as part of the VM model view that was provided by the user during the VM Create/Update operation.",
                            AllowedValues = new List<string> { "instanceView", "resiliencyView", "userData" }
                        },
                    }
                },
                new Command
                {
                    Name = "list",
                    ShortSummary = "List all of the virtual machines in the specified resource group. Use the nextLink property in the response to get the next page of virtual machines.",
                    Parameters = new List<Parameter>
                    {
                        new Parameter<string>
                        {
                            Name = "resourceGroup",
                            Aliases = new List<string> { "--resource-group", "-g" },
                            ShortSummary = "Name of resource group.",
                            IsRequired = true,
                        },
                        new Parameter<string>
                        {
                            Name = "expand",
                            Aliases = new List<string> { "--expand" },
                            ShortSummary = "The expand expression to apply on the operation.",
                            LongSummary = "The expand expression to apply on the operation. 'InstanceView' retrieves a snapshot of the runtime properties of the virtual machine that is managed by the platform and can change outside of control plane operations. 'UserData' retrieves the UserData property as part of the VM model view that was provided by the user during the VM Create/Update operation.",
                            AllowedValues = new List<string> { "instanceView", "resiliencyView", "userData" }
                        },
                        new Parameter<string>
                        {
                            Name = "filter",
                            Aliases = new List<string> { "--filter" },
                            ShortSummary = "The system query option to filter VMs returned in the response.",
                            LongSummary = "The system query option to filter VMs returned in the response. Allowed value is 'virtualMachineScaleSet/id' eq /subscriptions/{subId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Compute/virtualMachineScaleSets/{vmssName}'",
                        },
                    }
                },
            }
        };
    }
}