/*
 * Copyright(c) 2026 Samsung Electronics Co., Ltd.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 *
 */

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Tizen.NUI
{
    internal static class DaliNativeLibrary
    {
        private const string Dali2Prefix = "libdali2-";
        private const string Dali3Prefix = "libdali3-";
        private static readonly Lazy<(IntPtr Handle, bool UseDali3)> Binder = new(LoadBinder);

#pragma warning disable CA2255 // Register before any assembly P/Invoke can run.
        [ModuleInitializer]
        internal static void Initialize()
        {
            Register(typeof(DaliNativeLibrary).Assembly);
        }
#pragma warning restore CA2255

        internal static void Register(Assembly assembly)
        {
            if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
            {
                NativeLibrary.SetDllImportResolver(assembly, Resolve);
            }
        }

        internal static string GetLibraryName(string libraryName)
        {
            return Binder.Value.UseDali3 ? GetDali3Name(libraryName) : libraryName;
        }

        private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (!libraryName.StartsWith(Dali2Prefix, StringComparison.Ordinal))
            {
                return IntPtr.Zero;
            }

            if (libraryName == NDalicPINVOKE.Lib)
            {
                return Binder.Value.Handle;
            }

            // All DALi extensions must use the same major version as the core binder.
            return Binder.Value.UseDali3
                ? NativeLibrary.Load(GetDali3Name(libraryName), assembly, searchPath)
                : IntPtr.Zero;
        }

        private static (IntPtr Handle, bool UseDali3) LoadBinder()
        {
            var assembly = typeof(DaliNativeLibrary).Assembly;
            if (NativeLibrary.TryLoad(NDalicPINVOKE.Lib, assembly, null, out var handle))
            {
                return (handle, false);
            }

            if (NativeLibrary.TryLoad(GetDali3Name(NDalicPINVOKE.Lib), assembly, null, out handle))
            {
                return (handle, true);
            }

            // Let the runtime report the original binding failure.
            return (IntPtr.Zero, false);
        }

        private static string GetDali3Name(string libraryName)
        {
            return Dali3Prefix + libraryName.Substring(Dali2Prefix.Length);
        }
    }
}
