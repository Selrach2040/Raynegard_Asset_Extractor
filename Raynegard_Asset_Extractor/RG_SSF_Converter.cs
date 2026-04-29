using System;
using System.Collections.Generic;
using System.Text;
using NAudio.Wave;

namespace Raynegard_Asset_Extractor
{
    public static class RG_SSF_Converter
    {
        public struct SSF_struct
        {
            public short RollingValue_0;
            public short RollingValue_1;
            public short RollingValue_2;
            public short RollingValue_3;
            public byte ChannelCount;
            public byte[] bytes_buffer;
            public SSF_struct(byte[] new_bytes, byte channelCount)
            {
                bytes_buffer = new_bytes;
                ChannelCount = channelCount;
            }

        }
        public static void Convert_SSF_to_WAV_and_save(byte[] SSF_Bytes, string outputFilePath, bool isBaseSSF)
        {
            if (SSF_Bytes.Length < 88) return;
            byte channelcount = SSF_Bytes[0x32];
            int sampleRate = BitConverter.ToInt32(SSF_Bytes, 0x34);
            bool loopEnabled = SSF_Bytes[0x48] != 0;
            long audioDataStart = loopEnabled ? 0x58 : 0x4C;
            long audioBytes = SSF_Bytes.Length - audioDataStart;
            long frameOffset = 0;

            if (!isBaseSSF)
            {

                long totalSamples = BitConverter.ToInt32(SSF_Bytes, 0x44);
                byte[] pcmData = new byte[audioBytes];
                Array.Copy(SSF_Bytes, audioDataStart, pcmData, 0, audioBytes);
                WavFileSaver(outputFilePath, pcmData, channelcount, sampleRate);
                return;
            }
            frameOffset = BitConverter.ToInt32(SSF_Bytes, 0x54);
            audioDataStart = frameOffset * 0x20 + 0x58 + (loopEnabled ? 0x0C : 0);

            /*
            Console.WriteLine($"File path:      {outputFilePath}");
            Console.WriteLine($"File size:      {SSF_Bytes.Length}");
            Console.WriteLine($"channelCount:   {channelcount}");
            Console.WriteLine($"Sample Rate:    {sampleRate}");
            Console.WriteLine($"loopEnabled:    {loopEnabled}");
            Console.WriteLine($"frame_offset:   {frameOffset}");
            Console.WriteLine($"audioDataStart: {audioDataStart}");
            */
            if (channelcount == 0)
            {
                Console.WriteLine("ChannelCount 0 defaulting to 2");
                channelcount = 2;
            }
            if (channelcount != 1 && channelcount != 2)
            {
                Console.WriteLine("InvalidCount 0 defaulting to 2");
                channelcount = 2;
            }

            SSF_Bytes = Convert_SSF_File(SSF_Bytes, audioDataStart, channelcount);
            WavFileSaver(outputFilePath, SSF_Bytes, channelcount, sampleRate);
        }
        public static byte[] Convert_SSF_File(byte[] SSF_Bytes, long audioDataStart, byte channelCount)
        {
            long SSF_position = audioDataStart;
            long bytes_Remaining = SSF_Bytes.Length - audioDataStart;
            int blockSize = channelCount * 16;

            /*
            Console.WriteLine($"audio_bytes:    {bytes_Remaining}");
            Console.WriteLine($"channelCount:   {channelCount}");
            Console.WriteLine($"blockSize:      {blockSize}");
            */

            byte[] audioBytes = new byte[0];

            List<byte[]> byteslist = new List<byte[]>();
            List<short> rolling_values = new List<short>() { 0, 0, 0, 0 };
            byte[] bytes_block_buffer = new byte[blockSize];
            SSF_struct ssf_struct = new SSF_struct(new byte[32], channelCount);

            while (bytes_Remaining >= blockSize)
            {

                Array.Copy(SSF_Bytes, SSF_position, bytes_block_buffer, 0, blockSize);
                bytes_Remaining -= blockSize;
                ssf_struct.bytes_buffer = bytes_block_buffer;
                ssf_struct = SSF_Operation_high(ssf_struct);
                audioBytes = ssf_struct.bytes_buffer;

                SSF_position += blockSize;
                byteslist.Add(audioBytes);
            }

            byte[] ConvertedData = byteslist.SelectMany(a => a).ToArray();
            return ConvertedData;
        }
        public static void WavFileSaver(string outputFilePath, byte[] Audio_Data, int channelCount, int sampleRate)
        {
            // Define the WaveFormat
            var waveFormat = new WaveFormat(sampleRate, 16, channelCount);

            // Create a MemoryStream from the byte array
            using (var stream = new MemoryStream(Audio_Data))
            {
                // Wrap the raw bytes in a RawSourceWaveStream, specifying the format
                using (var rawSource = new RawSourceWaveStream(stream, waveFormat))
                {
                    // Create the WAV file
                    Directory.CreateDirectory(Path.GetDirectoryName(outputFilePath));
                    WaveFileWriter.CreateWaveFile(outputFilePath, rawSource);
                }
            }
        }
        public static byte[] Shorts_To_Bytes(short[] shorts)
        {
            byte[] bytes = new byte[shorts.Length * 2];
            int i = 0;
            foreach (short item in shorts)
            {
                bytes[i] = BitConverter.GetBytes(item)[0];
                bytes[i + 1] = BitConverter.GetBytes(item)[1];
                i += 2;
            }
            return bytes;
        }

        public static short[] Shorts_Zipper(short[] un_zipped_shorts, int channelCount)
        {
            if (channelCount == 1) return un_zipped_shorts;
            int samplesPerChannel = un_zipped_shorts.Length / channelCount;
            short[] ordered_shorts = new short[un_zipped_shorts.Length];
            if (un_zipped_shorts.Length % 2 != 0) Console.Error.WriteLine("Uneven Zipper Input");
            for (int j = 0; j < channelCount; j++)
            {
                for (int i = 0; i < samplesPerChannel; i++)
                {
                    ordered_shorts[j + (i * channelCount)] = un_zipped_shorts[i + (j * samplesPerChannel)];
                }
            }
            return ordered_shorts;
        }
        public static SSF_struct SSF_Operation_high(SSF_struct ssf_struct)
        {
            byte[] buffer = ssf_struct.bytes_buffer;
            int channelCount = ssf_struct.ChannelCount;

            if (buffer.Length < channelCount * 16)
            {
                Console.Error.WriteLine($"Buffer too small for {channelCount} channels");
                //return ssf_struct;
            }
            Array.Resize(ref buffer, channelCount * 16 + 4);
            short[] rollingValues = new short[]
             {
                ssf_struct.RollingValue_0,
                ssf_struct.RollingValue_1,
                ssf_struct.RollingValue_2,
                ssf_struct.RollingValue_3
            };

            short[] Sound_Shorts = new short[30 * channelCount];
            int return_buffer_counter = 0;
            short Value_0 = 0;
            short Value_1 = 0;
            short dx = 0;

            int byte_pos_counter = 1;
            for (int i = 0; i < channelCount; i++)
            {

                Value_0 = rollingValues[i * 2];
                Value_1 = rollingValues[i * 2 + 1];

                byte_pos_counter = (i * 16) + 1;
                for (int j = 0; j < 30; j++) // 0x1E 30 - we do 15 twice
                {
                    int int32_value = BitConverter.ToInt32(buffer, byte_pos_counter);
                    if ((j & 1) == 0)//check if j is even
                    {
                        int32_value = int32_value & 0x0F;//get lower bits
                        int32_value = int32_value << 0x0C;
                    }
                    else
                    {
                        int32_value = int32_value & 0xF0;//get upper bits
                        int32_value = int32_value << 8;
                        byte_pos_counter++;
                    }
                    byte cl = (byte)(buffer[16 * i] & 0x0F);
                    dx = (short)int32_value;
                    dx = (short)(dx >> cl);

                    int dwordvalue = (byte)((buffer[16 * i] >> 4) & 7);

                    if (dwordvalue != 0)
                    {
                        int ecx = Value_0;
                        int edx = Value_1;

                        ecx *= GetDwordThing(dwordvalue);
                        edx *= GetDwordThing2(dwordvalue);
                        ecx += edx;
                        ecx = ecx >> 6;
                        dx += (short)ecx;
                    }
                    Value_1 = Value_0;
                    Value_0 = dx;

                    Sound_Shorts[return_buffer_counter] = dx;
                    return_buffer_counter += 1;
                }
                if (i == 0)
                {
                    ssf_struct.RollingValue_0 = Value_0;
                    ssf_struct.RollingValue_1 = Value_1;
                }
                else
                {
                    ssf_struct.RollingValue_2 = Value_0;
                    ssf_struct.RollingValue_3 = Value_1;
                }
                byte_pos_counter = 17;
            }

            Sound_Shorts = Shorts_Zipper(Sound_Shorts, channelCount);
            ssf_struct.bytes_buffer = Shorts_To_Bytes(Sound_Shorts);
            return ssf_struct;
        }

        public static int GetDwordThing(int i)
        {
            switch (i)
            {
                case 1: return 0x3C;
                case 2: return 0x73;
                case 3: return 0x62;
                case 4: return 0x7A;
                default: return 0;
            }
        }
        public static int GetDwordThing2(int i)
        {
            byte[] value = new byte[4];
            switch (i)
            {
                case 2:
                    value = [0xCC, 0xFF, 0xFF, 0xFF];
                    break;
                case 3:
                    value = [0xC9, 0xFF, 0xFF, 0xFF];
                    break;
                case 4:
                    value = [0xC4, 0xFF, 0xFF, 0xFF];
                    break;
            }
            return BitConverter.ToInt32(value);
        }
    }
}