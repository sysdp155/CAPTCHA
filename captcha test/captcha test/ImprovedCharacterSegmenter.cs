using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

public class ImprovedCharacterSegmenter
{
    public class CharacterBounds
    {
        public int StartX { get; set; }
        public int EndX { get; set; }
        public int StartY { get; set; }
        public int EndY { get; set; }
        public int Width => EndX - StartX + 1;
        public int Height => EndY - StartY + 1;
    }
    
    public List<Bitmap> SegmentCharacters(Bitmap captcha)
    {
        var characters = new List<Bitmap>();
        
        try
        {
            // 1. Convert to grayscale and find character bounds
            var bounds = FindCharacterBounds(captcha);
            
            // 2. Extract each character
            foreach (var bound in bounds)
            {
                var charBitmap = ExtractCharacter(captcha, bound);
                if (charBitmap != null)
                {
                    characters.Add(charBitmap);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Character segmentation failed: {ex.Message}");
            // Fallback: return original image
            characters.Add(new Bitmap(captcha));
        }
        
        return characters;
    }
    
    private List<CharacterBounds> FindCharacterBounds(Bitmap image)
    {
        var bounds = new List<CharacterBounds>();
        
        // Create vertical projection (count black pixels in each column)
        var projection = new int[image.Width];
        
        for (int x = 0; x < image.Width; x++)
        {
            for (int y = 0; y < image.Height; y++)
            {
                var pixel = image.GetPixel(x, y);
                var brightness = (pixel.R + pixel.G + pixel.B) / 3;
                
                // Count dark pixels (likely text)
                if (brightness < 128)
                {
                    projection[x]++;
                }
            }
        }
        
        // Find character boundaries using projection
        var inCharacter = false;
        var charStart = 0;
        var minCharWidth = 3; // Minimum character width
        var minGap = 1; // Minimum gap between characters
        
        for (int x = 0; x < projection.Length; x++)
        {
            if (!inCharacter && projection[x] > 0)
            {
                // Start of character
                charStart = x;
                inCharacter = true;
            }
            else if (inCharacter && (projection[x] == 0 || x == projection.Length - 1))
            {
                // End of character (or end of image)
                var charEnd = (x == projection.Length - 1 && projection[x] > 0) ? x : x - 1;
                var charWidth = charEnd - charStart + 1;
                
                if (charWidth >= minCharWidth)
                {
                    // Find vertical bounds for this character
                    var verticalBounds = FindVerticalBounds(image, charStart, charEnd);
                    
                    bounds.Add(new CharacterBounds
                    {
                        StartX = charStart,
                        EndX = charEnd,
                        StartY = verticalBounds.top,
                        EndY = verticalBounds.bottom
                    });
                }
                
                inCharacter = false;
            }
        }
        
        // Handle connected characters by splitting wide segments
        bounds = SplitConnectedCharacters(bounds, image);
        
        return bounds;
    }
    
    private (int top, int bottom) FindVerticalBounds(Bitmap image, int startX, int endX)
    {
        int top = image.Height;
        int bottom = 0;
        
        for (int x = startX; x <= endX; x++)
        {
            for (int y = 0; y < image.Height; y++)
            {
                var pixel = image.GetPixel(x, y);
                var brightness = (pixel.R + pixel.G + pixel.B) / 3;
                
                if (brightness < 128) // Dark pixel
                {
                    top = Math.Min(top, y);
                    bottom = Math.Max(bottom, y);
                }
            }
        }
        
        // Add some padding
        top = Math.Max(0, top - 2);
        bottom = Math.Min(image.Height - 1, bottom + 2);
        
        return (top, bottom);
    }
    
    private List<CharacterBounds> SplitConnectedCharacters(List<CharacterBounds> bounds, Bitmap image)
    {
        var result = new List<CharacterBounds>();
        var avgCharWidth = bounds.Count > 0 ? bounds.Average(b => b.Width) : 15;
        var maxCharWidth = avgCharWidth * 1.8; // Characters wider than this are likely connected
        
        foreach (var bound in bounds)
        {
            if (bound.Width > maxCharWidth)
            {
                // Try to split this wide character
                var splitBounds = AttemptCharacterSplit(bound, image, avgCharWidth);
                result.AddRange(splitBounds);
            }
            else
            {
                result.Add(bound);
            }
        }
        
        return result;
    }
    
    private List<CharacterBounds> AttemptCharacterSplit(CharacterBounds wideBound, Bitmap image, double avgWidth)
    {
        var result = new List<CharacterBounds>();
        
        // Look for vertical gaps within the wide character
        var localProjection = new int[wideBound.Width];
        
        for (int i = 0; i < wideBound.Width; i++)
        {
            int x = wideBound.StartX + i;
            for (int y = wideBound.StartY; y <= wideBound.EndY; y++)
            {
                var pixel = image.GetPixel(x, y);
                var brightness = (pixel.R + pixel.G + pixel.B) / 3;
                
                if (brightness < 128)
                {
                    localProjection[i]++;
                }
            }
        }
        
        // Find the best split point (minimum in projection)
        var minProjection = localProjection.Min();
        var splitPoints = new List<int>();
        
        for (int i = 1; i < localProjection.Length - 1; i++)
        {
            if (localProjection[i] <= minProjection + 1) // Allow some tolerance
            {
                splitPoints.Add(i);
            }
        }
        
        if (splitPoints.Count > 0)
        {
            // Split at the middle point
            var splitPoint = splitPoints[splitPoints.Count / 2];
            
            // Create two character bounds
            result.Add(new CharacterBounds
            {
                StartX = wideBound.StartX,
                EndX = wideBound.StartX + splitPoint - 1,
                StartY = wideBound.StartY,
                EndY = wideBound.EndY
            });
            
            result.Add(new CharacterBounds
            {
                StartX = wideBound.StartX + splitPoint + 1,
                EndX = wideBound.EndX,
                StartY = wideBound.StartY,
                EndY = wideBound.EndY
            });
        }
        else
        {
            // Can't split, return original
            result.Add(wideBound);
        }
        
        return result;
    }
    
    private Bitmap ExtractCharacter(Bitmap source, CharacterBounds bounds)
    {
        try
        {
            // Ensure bounds are valid
            var width = Math.Max(1, bounds.Width);
            var height = Math.Max(1, bounds.Height);
            
            var charBitmap = new Bitmap(width, height);
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var sourceX = bounds.StartX + x;
                    var sourceY = bounds.StartY + y;
                    
                    if (sourceX < source.Width && sourceY < source.Height)
                    {
                        charBitmap.SetPixel(x, y, source.GetPixel(sourceX, sourceY));
                    }
                    else
                    {
                        charBitmap.SetPixel(x, y, Color.White); // Fill with white if out of bounds
                    }
                }
            }
            
            return charBitmap;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Character extraction failed: {ex.Message}");
            return null;
        }
    }
    
    // Method to visualize segmentation for debugging
    public Bitmap VisualizeSegmentation(Bitmap source)
    {
        var result = new Bitmap(source);
        var bounds = FindCharacterBounds(source);
        
        using (var g = Graphics.FromImage(result))
        {
            var pen = new Pen(Color.Red, 2);
            
            foreach (var bound in bounds)
            {
                var rect = new Rectangle(bound.StartX, bound.StartY, bound.Width, bound.Height);
                g.DrawRectangle(pen, rect);
            }
        }
        
        return result;
    }
}