/*
 * Copyright(c) 2020 Samsung Electronics Co., Ltd.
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
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tizen.Applications.Exceptions;

namespace Tizen.NUI.WindowSystem.Shell
{
    /// <summary>
    /// Basic handle of Tizen Window System Shell.
    /// </summary>
    /// <remarks>
    /// This class is a basic handle class for other class in Tizen Window System Shell.
    /// TizenShell serves as the entry point for interacting with the other subclass of Tizen Window System Shell.
    /// </remarks>
    /// <since_tizen> 8 </since_tizen>
    public class TizenShell : IDisposable
    {
        private IntPtr _tzsh;
        private bool disposed = false;
        private bool isDisposeQueued = false;

        internal void ErrorCodeThrow(int error)
        {
            if (error == (int)Interop.TizenShell.ErrorCode.None)
            {
                return;
            }
            else if (error == (int)Interop.TizenShell.ErrorCode.OutOfMemory)
            {
                throw new Tizen.Applications.Exceptions.OutOfMemoryException("Out of Memory");
            }
            else if (error == (int)Interop.TizenShell.ErrorCode.InvalidParameter)
            {
                throw new ArgumentException("Invalid Parameter");
            }
            else if (error == (int)Interop.TizenShell.ErrorCode.PermissionDenied)
            {
                throw new PermissionDeniedException("Permission denied");
            }
            else if (error == (int)Interop.TizenShell.ErrorCode.NotSupported)
            {
                throw new NotSupportedException("Not Supported");
            }
            else if (error == (int)Interop.TizenShell.ErrorCode.NoService)
            {
                throw new InvalidOperationException("No Service");
            }
            else
            {
                throw new InvalidOperationException("Unknown Error");
            }
        }

        /// <summary>
        /// The constructor of TizenShell class.
        /// </summary>
        /// <exception cref="Tizen.Applications.Exceptions.OutOfMemoryException">Thrown when the memory is not enough to allocate.</exception>
        /// <exception cref="ArgumentException">Thrown when failed of invalid argument.</exception>
        /// <since_tizen> 8 </since_tizen>
        public TizenShell()
        {
#if BUILD_TCORE_ENABLE
            _tzsh = Interop.TizenShell.Create((int)Interop.TizenShell.ToolKitType.TcoreWayland);
#elif !BUILD_EFL_DISABLE
            _tzsh = Interop.TizenShell.Create((int)Interop.TizenShell.ToolKitType.Efl);
#endif
            if (_tzsh == IntPtr.Zero)
            {
                int err = Tizen.Internals.Errors.ErrorFacts.GetLastResult();
                ErrorCodeThrow(err);
            }
        }

        /// <summary>
        /// The destructor of TizenShell class.
        /// </summary>
        /// <since_tizen> 8 </since_tizen>
        ~TizenShell()
        {
            if (!isDisposeQueued)
            {
                isDisposeQueued = true;
                DisposeQueue.Instance.Add(this);
            }
        }

        /// <summary>
        /// Dispose the TizenShell instance explicitly.
        /// </summary>
        /// <exception cref="MemberAccessException">Thrown when private memeber is a corrupted.</exception>
        /// <since_tizen> 8 </since_tizen>
        public void Dispose()
        {
            if (isDisposeQueued)
            {
                Dispose(DisposeTypes.Implicit);
            }
            else
            {
                Dispose(DisposeTypes.Explicit);
                GC.SuppressFinalize(this);
            }
        }

        /// <inheritdoc/>
        protected virtual void Dispose(DisposeTypes type)
        {
            int res;

            if (!disposed)
            {
                if (_tzsh != IntPtr.Zero)
                {
                    res = Interop.TizenShell.Destroy(_tzsh);
                    try
                    {
                        ErrorCodeThrow(res);
                    }
                    catch (ArgumentException)
                    {
                        throw new MemberAccessException("TizehShell is a corrupted");
                    }
                    _tzsh = IntPtr.Zero;
                }
                disposed = true;
            }
        }

        internal IntPtr GetNativeHandle()
        {
            return _tzsh;
        }

        internal int GetWindowId(IntPtr window)
        {
#if BUILD_TCORE_ENABLE
            int result = global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.WindowGetResourceId(window, out uint id);
            ErrorCodeThrow(result);
            if (id == 0)
            {
                result = global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.WindowGetDisplay(window, out IntPtr display);
                ErrorCodeThrow(result);
                if (display != IntPtr.Zero)
                {
                    result = global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.DisplaySync(display);
                    ErrorCodeThrow(result);
                    result = global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.WindowGetResourceId(window, out id);
                    ErrorCodeThrow(result);
                }
            }
            if (id == 0)
                throw new InvalidOperationException("Native window has no resource ID");

            return unchecked((int)id);
#elif !BUILD_EFL_DISABLE
            return global::Tizen.NUI.WindowSystem.Interop.EcoreWl2.GetWindowId(window);
#endif
        }

#if BUILD_TCORE_ENABLE
        internal void GetWindowScreenSize(IntPtr window, out int width, out int height)
        {
            width = 0;
            height = 0;

            int result = global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.WindowGetDisplay(window, out IntPtr display);
            ErrorCodeThrow(result);
            if (display == IntPtr.Zero)
            {
                return;
            }

            // Output handles are borrowed; only the returned GList nodes are freed below.
            IntPtr outputList = IntPtr.Zero;
            try
            {
                result = global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.DisplayGetOutputDeviceList(display, out outputList);
                ErrorCodeThrow(result);
                if (outputList == IntPtr.Zero)
                {
                    return;
                }

                global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.GList firstOutput = global::System.Runtime.InteropServices.Marshal.PtrToStructure<global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.GList>(outputList);
                if (firstOutput.Data != IntPtr.Zero)
                {
                    result = global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.OutputDeviceGetGeometry(firstOutput.Data, out width, out height);
                    ErrorCodeThrow(result);
                }
            }
            finally
            {
                if (outputList != IntPtr.Zero)
                {
                    global::Tizen.NUI.WindowSystem.Interop.TizenCoreWl.GListFree(outputList);
                }
            }
        }
#endif
    }
}
