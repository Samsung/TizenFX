/*
 * Copyright(c) 2024 Samsung Electronics Co., Ltd.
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

namespace Tizen.AIAvatar
{
    internal sealed class Interop
    {
        internal static partial class Libraries
        {
#pragma warning disable CA2255 // Register before any assembly P/Invoke can run.
            [global::System.Runtime.CompilerServices.ModuleInitializer]
            internal static void InitializeDaliResolver()
            {
                Tizen.NUI.DaliNativeLibrary.Register(typeof(Libraries).Assembly);
            }
#pragma warning restore CA2255

            public const string Scene3D = "libdali2-csharp-binder-scene3d.so";
        }

        [global::System.Runtime.InteropServices.DllImport(Libraries.Scene3D, EntryPoint = "CSharp_Dali_SceneView_Property_AlphaMaskURL_get")]
        public static extern int AlphaMaskURLGet();

        [global::System.Runtime.InteropServices.DllImport(Libraries.Scene3D, EntryPoint = "CSharp_Dali_SceneView_Property_MaskContentScale_get")]
        public static extern int MaskContentScaleGet();

        [global::System.Runtime.InteropServices.DllImport(Libraries.Scene3D, EntryPoint = "CSharp_Dali_SceneView_Property_CropToMask_get")]
        public static extern int CropToMaskGet();

    }
}
