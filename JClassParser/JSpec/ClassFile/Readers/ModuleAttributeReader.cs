namespace JClassParser.JSpec.ClassFile.Readers
{
    internal static class ModuleAttributeReader
    {
        public static ModuleAttribute ReadModule(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            string moduleName = Utils.ResolveModuleName(constantPool, Utils.ReadU2(data, ref offset));
            var flags = (ModuleFlags)Utils.ReadU2(data, ref offset);
            string? version = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset));
            ushort reqCount = Utils.ReadU2(data, ref offset);
            var requires = new ModuleRequiresEntry[reqCount];

            for (int i = 0; i < reqCount; i++)
            {
                string reqModule = Utils.ResolveModuleName(constantPool, Utils.ReadU2(data, ref offset));
                var reqFlags = (ModuleRequiresFlags)Utils.ReadU2(data, ref offset);
                string? reqVer = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset));
                requires[i] = new ModuleRequiresEntry(reqModule, reqFlags, reqVer);
            }

            ushort expCount = Utils.ReadU2(data, ref offset);
            var exports = new ModuleExportsEntry[expCount];

            for (int i = 0; i < expCount; i++)
            {
                string pkg = Utils.ResolvePackageName(constantPool, Utils.ReadU2(data, ref offset));
                var expFlags = (ModuleExportsFlags)Utils.ReadU2(data, ref offset);
                ushort toCount = Utils.ReadU2(data, ref offset);
                var toModules = new string[toCount];
                
                for (int j = 0; j < toCount; j++)
                    toModules[j] = Utils.ResolveModuleName(constantPool, Utils.ReadU2(data, ref offset));
                
                exports[i] = new ModuleExportsEntry(pkg, expFlags, toModules);
            }

            ushort opensCount = Utils.ReadU2(data, ref offset);
            var opens = new ModuleOpensEntry[opensCount];

            for (int i = 0; i < opensCount; i++)
            {
                string pkg = Utils.ResolvePackageName(constantPool, Utils.ReadU2(data, ref offset));
                var opensFlags = (ModuleOpensFlags)Utils.ReadU2(data, ref offset);
                ushort toCount = Utils.ReadU2(data, ref offset);
                var toModules = new string[toCount];
                
                for (int j = 0; j < toCount; j++)
                    toModules[j] = Utils.ResolveModuleName(constantPool, Utils.ReadU2(data, ref offset));
                
                opens[i] = new ModuleOpensEntry(pkg, opensFlags, toModules);
            }

            ushort usesCount = Utils.ReadU2(data, ref offset);
            var uses = new string[usesCount];

            for (int i = 0; i < usesCount; i++)
                uses[i] = Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset));
            
            ushort provCount = Utils.ReadU2(data, ref offset);
            var provides = new ModuleProvidesEntry[provCount];

            for (int i = 0; i < provCount; i++)
            {
                string service = Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset));
                ushort withCount = Utils.ReadU2(data, ref offset);
                var withClasses = new string[withCount];

                for (int j = 0; j < withCount; j++)
                    withClasses[j] = Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset));
               
                provides[i] = new ModuleProvidesEntry(service, withClasses);
            }

            return new ModuleAttribute(moduleName, flags, version, requires, exports, opens, uses, provides);
        }
    }
}
