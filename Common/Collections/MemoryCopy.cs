using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Common.Collections
{
    public static unsafe class MemoryCopy
    {
        public static void Copy<T>(void* source, T[] destination, int length) where T : unmanaged
        {
            if (length > 0)
            {
                fixed (T* destinationPointer = &destination[0])
                {

                    System.Buffer.MemoryCopy(source, destinationPointer, length, length);
                }
            }
        }

        public static void Copy<T>(T[] source, int sourceOffset, void* destination, int destinationOffset, int length) where T : unmanaged
        {
            if (length > 0)
            {
                fixed (T* sourcePointer = &source[sourceOffset])
                {
                    T* destinationPointer = (T*)destination + destinationOffset;

                    Buffer.MemoryCopy(sourcePointer, destinationPointer, length, length);
                }
            }
        }

        [MethodImpl(256)]
        public static void Copy(void* source, int sourceOffset, byte[] destination, int destinationOffset, int length)
        {
            if (length > 0)
            {
                fixed (byte* destinationPointer = &destination[destinationOffset])
                {
                    byte* sourcePointer = (byte*)source + sourceOffset;

                    Buffer.MemoryCopy(sourcePointer, destinationPointer, length, length);
                }
            }
        }

        [MethodImpl(256)]
        public static void Copy(byte[] source, int sourceOffset, void* destination, int destinationOffset, int length)
        {
            if (length > 0)
            {
                fixed (byte* sourcePointer = &source[sourceOffset])
                {
                    byte* destinationPointer = (byte*)destination + destinationOffset;

                    Buffer.MemoryCopy(sourcePointer, destinationPointer, length, length);
                }
            }
        }

        [MethodImpl(256)]
        public static void Copy(byte[] source, int sourceOffset, IntPtr destination, int destinationOffset, int length)
        {
            if (length > 0)
            {
                fixed (byte* sourcePointer = &source[sourceOffset])
                {
                    byte* destinationPointer = (byte*)destination + destinationOffset;

                    Buffer.MemoryCopy(sourcePointer, destinationPointer, length, length);
                }
            }
        }

        [MethodImpl(256)]
        public static void Copy(byte[] source, int sourceOffset, byte[] destination, int destinationOffset, int length)
        {
            if (length > 0)
            {
                fixed (byte* sourcePointer = &source[sourceOffset])
                {
                    fixed (byte* destinationPointer = &destination[destinationOffset])
                    {
                        Buffer.MemoryCopy(sourcePointer, destinationPointer, length, length);
                    }
                }
            }
        }

        public static void Copy<T>(byte[] source, T[] destination) where T : unmanaged
        {
            if (source.Length > 0)
            {
                fixed (byte* sourcePointer = &source[0])
                {
                    fixed (T* destinationPointer = &destination[0])
                    {
                        Buffer.MemoryCopy(sourcePointer, destinationPointer, source.Length, source.Length);
                    }
                }
            }
        }

        public static void Copy<T>(T[] source, byte[] destination) where T : unmanaged
        {
            if (destination.Length > 0)
            {
                fixed (T* sourcePointer = &source[0])
                {
                    fixed (byte* destinationPointer = &destination[0])
                    {
                        Buffer.MemoryCopy(sourcePointer, destinationPointer, destination.Length, destination.Length);
                    }
                }
            }
        }
    }
}
