using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;


namespace Raynegard_Asset_Extractor
{
    public class RG_IMG_Converter
    {

        public static int[] Extract_Pixels(byte[] file_data, int X_size, int Y_size, int[] Palette)
        {
            long pixel_count = (long)X_size * (long)Y_size;
            int[] Raw_Pixels = new int[pixel_count];

            for (int i = 0; i < pixel_count; i++)
            {
                int palette_index = file_data[i];
                int color = Palette[palette_index];
                Raw_Pixels[i] = color;
            }
            return Raw_Pixels;
        }
        public static int[] Extract_Pixels(byte[] file_data, int X_size, int Y_size)//, int[,] Supplied_Palette)
        {
            int P_size = BitConverter.ToUInt16(file_data, 0);
            long pixel_count = (long)X_size * (long)Y_size;
            long palette_size = P_size * 3;

            int[] Raw_Pixels = new int[pixel_count];
            int[,] palette_data = new int[P_size, 3];

            for (int i = 0; i < P_size; i++)
            {
                palette_data[i, 0] = file_data[8 + (i * 3)];
                palette_data[i, 1] = file_data[8 + (i * 3) + 1];
                palette_data[i, 2] = file_data[8 + (i * 3) + 2];
            }
            for (int i = 0; i < pixel_count; i++)
            {
                int next_pixel = file_data[8 + palette_size + i];
                int v_1 = palette_data[next_pixel, 0];
                int v_2 = palette_data[next_pixel, 1];
                int v_3 = palette_data[next_pixel, 2];
                int dword_4E6B2C = 1;

                if (dword_4E6B2C != 0)
                {
                    v_1 = v_1 & 0xF8;
                    v_2 = v_2 & 0xFC;

                    v_1 = (v_1 << 5);
                    v_1 = (v_1 | v_2);
                    v_1 = (v_1 << 3);

                    v_3 = (v_3 >> 3);
                    v_1 = v_1 | v_3;
                }
                else
                {
                    v_1 = v_1 & 0xF8;
                    v_2 = v_2 & 0xF8;

                    v_1 = (v_1 << 5);
                    v_1 = (v_1 | v_2);
                    v_1 = (v_1 << 2);

                    v_3 = (v_3 >> 3);
                    v_1 = v_1 | v_3;
                }
                Raw_Pixels[i] = v_1;
            }
            return Raw_Pixels;
        }
        public static Bitmap Make_Image(int x_size, int y_size, int[] array)
        {
            Bitmap bitmap = new Bitmap(x_size, y_size);
            // 2. Iterate through each pixel and set its color
            for (int y = 0; y < y_size; y++)
            {
                for (int x = 0; x < x_size; x++)
                {
                    int index = (y * x_size) + x;

                    int color = array[index];
                    int red = (color >> 11) & 0x1F;
                    int green = (color >> 5) & 0x3F;
                    int blue = color & 0x1F;

                    red = (red << 3) | (red >> 2);
                    green = (green << 2) | (green >> 4);
                    blue = (blue << 3) | (blue >> 2);
                    int color32 = (0xFF << 24) | (red << 16) | (green << 8) | blue;

                    Color newcolor = Color.FromArgb(blue, green, red);

                    bitmap.SetPixel(x, y, newcolor);
                }
            }
            return bitmap;
        }
        public static Bitmap Make_Imagev2(int x_size, int y_size, int[] array)
        {

            Bitmap bitmap = new Bitmap(x_size, y_size);
            // 2. Iterate through each pixel and set its color
            for (int y = 0; y < y_size; y++)
            {
                for (int x = 0; x < x_size; x++)
                {
                    int index = (y * x_size) + x;

                    int color = array[index];

                    // 1. Extract 1-bit Alpha and 5-bit R, G, B channels
                    int a1 = (color >> 15) & 0x01;
                    int r5 = (color >> 10) & 0x1F;
                    int g5 = (color >> 5) & 0x1F;
                    int b5 = (color & 0x1F);

                    // 2. Scale to 8-bit using bit replication (e.g., r5 << 3 | r5 >> 2)
                    // This maps 0-31 perfectly to 0-255.
                    int a8 = (a1 == 1) ? 0xFF : 0x00;
                    int r8 = (r5 << 3) | (r5 >> 2);
                    int g8 = (g5 << 3) | (g5 >> 2);
                    int b8 = (b5 << 3) | (b5 >> 2);

                    // 3. Pack into 32-bit ARGB [AA RR GG BB]
                    color = ((a8 << 24) | (r8 << 16) | (g8 << 8) | b8);
                    Color newcolor = Color.FromArgb(color);
                    bitmap.SetPixel(x, y, newcolor);
                }
            }
            return bitmap;
        }
    }
}
