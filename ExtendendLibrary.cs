using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.Json;

namespace Akimbo_Ace
{
    /// <summary>
    /// Provides extended mathematical utility methods, including functions for interpolation and smoothing
    /// calculations.
    /// </summary>
    /// <remarks>This class contains static methods that supplement the standard mathematical operations
    /// available in .NET. All members are thread-safe and can be used without instantiating the class.</remarks>
    public static class ExtendedUtil
    {
        /// <summary>
        /// Calculates the linear interpolation between two values based on a smoothing factor.
        /// </summary>
        /// <remarks>If <paramref name="Smooth"/> is outside the range 0 to 1, the result will be
        /// extrapolated beyond the <paramref name="Current"/> and <paramref name="Target"/> values.</remarks>
        /// <param name="Current">The starting value to interpolate from.</param>
        /// <param name="Target">The target value to interpolate toward.</param>
        /// <param name="Smooth">The interpolation factor, typically between 0 and 1. A value of 0 returns <paramref name="Current"/>; a
        /// value of 1 returns <paramref name="Target"/>.</param>
        /// <returns>A single-precision floating-point value representing the interpolated result between <paramref
        /// name="Current"/> and <paramref name="Target"/>.</returns>
        public static float Lerp(float Current, float Target, float Smooth)
        {
            return Current * (1 - Smooth) + Target * Smooth;
        }
        /// <summary>
        /// Calculates the linear interpolate betwen two vectors based on a smoothing factor
        /// <remarks>If <paramref name="Smooth"/> is outside the range 0 to 1, the result will be
        /// extrapolated beyond the <paramref name="Current"/> and <paramref name="Target"/> values.</remarks>
        /// <param name="Current">The starting value to interpolate from.</param>
        /// <param name="Target">The target value to interpolate toward.</param>
        /// <param name="Smooth">The interpolation factor, typically between 0 and 1. A value of 0 returns <paramref name="Current"/>; a
        /// value of 1 returns <paramref name="Target"/>.</param>
        /// <returns>A Vector2 representing the interpolated result between <paramref
        /// name="Current"/> and <paramref name="Target"/>.</returns>
        public static Vector2 Lerp(Vector2 Current, Vector2 Target, float Smooth)
        {
            return new Vector2(Current.X * (1 - Smooth) + Target.X * Smooth, Current.Y * (1 - Smooth) + Target.Y * Smooth);
        }
        /// <summary>
        /// Rotates a vector.
        /// </summary>
        /// <param name="v">Vector to rotate</param>
        /// <param name="angle">Rotation amount in radians</param>
        /// <returns></returns>
        public static Vector2 Rotate(Vector2 v, float angle)
        {
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);
            return new Vector2(
                v.X * cos - v.Y * sin,
                v.X * sin + v.Y * cos
            );
        }
        /// <summary>
        /// Interpolates between two angles in radians, ensuring the shortest path around the circle.
        /// </summary>
        /// <remarks>This method handles angle wrapping so that interpolation always occurs along the
        /// shortest arc between the two angles. The result is suitable for smooth transitions in circular or rotational
        /// contexts, such as animations or directional calculations.</remarks>
        /// <param name="current">The starting angle, in radians, from which interpolation begins.</param>
        /// <param name="target">The target angle, in radians, to which interpolation is performed.</param>
        /// <param name="smooth">The interpolation factor between 0 and 1. A value of 0 returns the starting angle; a value of 1 returns the
        /// target angle.</param>
        /// <returns>A float representing the interpolated angle in radians, adjusted to follow the shortest circular path
        /// between the starting and target angles.</returns>
        public static float RadialLerp(float current, float target, float smooth)
        {
            return current + ((target - current + MathF.PI) % (MathF.Tau) - MathF.PI) * smooth;
        }
        /// <summary>
        /// Wraps the angle from limits -2 PI, and 2 PI
        /// </summary>
        /// <param name="angle">Angle to wrap</param>
        /// <returns>Resultant angle</returns>
        public static float WrapAngle(float angle)
        {
            while (angle <= -MathF.PI) angle += MathF.Tau;
            while (angle > MathF.PI) angle -= MathF.Tau;
            return angle;
        }
        /// <summary>
        /// Calculates the next value in an exponential interpolation sequence between an initial and target value,
        /// based on the current position and speed.
        /// </summary>
        /// <remarks>This method is useful for smooth transitions between values, such as animating
        /// properties or simulating gradual changes. The interpolation will not overshoot the target value. If the step
        /// between current and initial values is very small, a minimum step is applied to avoid stagnation.</remarks>
        /// <param name="Current">The current value in the interpolation sequence. Typically represents the latest computed or measured value.</param>
        /// <param name="Initial">The starting value of the interpolation. Used as the reference point for calculating the interpolation step.</param>
        /// <param name="Target">The target value to interpolate towards. The method will not advance past this value.</param>
        /// <param name="Speed">The speed factor controlling how quickly the interpolation progresses. Must be positive; higher values
        /// result in slower transitions.</param>
        /// <returns>The next interpolated value, adjusted according to the speed and direction. Returns the current value if the
        /// interpolation has reached or passed the target.</returns>
        public static float Expo(float Current, float Initial, float Target, float Speed)
        {
            float step = Math.Abs(Current - Initial);
            if (step == 0) step = 0.1f;
            if (Speed == 0) Speed = 0.1f;
            if (Initial > Target && Current < Target) return Current;
            if (Initial < Target && Current > Target) return Current;
            return Current + (MathF.Sign(Target- Initial) *step) / (Speed * 50);
        }

        /// <summary>
        /// Reads and creates a new dictionary from a JSON file.
        /// </summary>
        /// <param name="filePath">The path to the JSON file.</param>
        /// <returns>The JSON file's information formatted into a readable Dictionary.</returns>
        public static Dictionary<string, object> ReadLevelData()
        {
            string savePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads", "AkimboAce", "LevelData.json"
                );
            string json;
            var options = new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip
            };
            if (File.Exists(savePath))
            {
                json = File.ReadAllText(savePath);
                var root = JsonDocument.Parse(json, options).RootElement;
                return (Dictionary<string, object>)ParseValue(root);
            }
            else
            {
                string path = "Content/LevelData.json";
                json = File.ReadAllText(path);
                var root = JsonDocument.Parse(json, options).RootElement;
                return (Dictionary<string, object>)ParseValue(root);
            }
        }

        /// <summary>
        /// Recursively parses a <see cref="JsonElement"/> into its corresponding CLR type.
        /// Objects become <see cref="Dictionary{String, Object}"/>, arrays become <see cref="List{Object}"/>,
        /// and primitives are mapped to their native C# equivalents.
        /// </summary>
        /// <param name="element">The <see cref="JsonElement"/> to parse.</param>
        /// <returns>
        /// A <see cref="Dictionary{String, Object}"/> for JSON objects, a <see cref="List{Object}"/> for JSON arrays,
        /// or a primitive value (<see cref="string"/>, <see cref="long"/>, <see cref="double"/>, <see cref="bool"/>, or <see langword="null"/>) for JSON primitives.
        /// </returns>
        private static object ParseValue(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    var dict = new Dictionary<string, object>();
                    foreach (var prop in element.EnumerateObject())
                        dict[prop.Name] = ParseValue(prop.Value);
                    return dict;

                case JsonValueKind.Array:
                    var list = new List<object>();
                    foreach (var item in element.EnumerateArray())
                        list.Add(ParseValue(item));
                    return list;

                case JsonValueKind.String: return element.GetString();
                case JsonValueKind.Number: return element.TryGetInt64(out long l) ? l : element.GetDouble();
                case JsonValueKind.True: return true;
                case JsonValueKind.False: return false;
                case JsonValueKind.Null: return null;
                default: return element.GetRawText();
            }
        }

        /// <summary>
        /// Adds (or updates) a single level inside a specific section (e.g. "Custom", "Training", "Bank").
        /// This only modifies the in-memory dictionary — you still call WriteJsonFile afterwards.
        /// </summary>
        /// <param name="data">The full dictionary returned by ReadLevelData</param>
        /// <param name="section">Which top-level section to write into ("Custom", "Training", etc.)</param>
        /// <param name="levelName">The name/key of the new level (e.g. "Level 1", "My Cool Map", "Tutorial 2")</param>
        /// <param name="levelData">The dictionary containing Title, Details, Time Limit, etc.</param>
        public static void AddLevelToSection(
            Dictionary<string, object> data,
            string section,
            string levelName,
            Dictionary<string, object> levelData)
        {
            if (!data.TryGetValue(section, out object sectionObj) ||
                sectionObj is not Dictionary<string, object> sectionDict)
            {
                sectionDict = new Dictionary<string, object>();
                data[section] = sectionDict;
            }
            sectionDict[levelName] = levelData;
        }
        /// <summary>
        /// Overwrites (replaces) an existing level in a specific section.
        /// If the level doesn't exist yet, it will still be created (same as Add).
        /// </summary>
        /// <param name="data">The full dictionary from ReadLevelData</param>
        /// <param name="section">Section name: "Custom", "Training", "Bank", etc.</param>
        /// <param name="levelName">Name of the level to overwrite (e.g. "Level 1")</param>
        /// <param name="levelData">The new level data dictionary</param>
        public static void OverwriteLevel(
            Dictionary<string, object> data,
            string section,
            string levelName,
            Dictionary<string, object> levelData)
        {
            if (!data.TryGetValue(section, out object sectionObj) ||
                sectionObj is not Dictionary<string, object> sectionDict)
            {
                sectionDict = new Dictionary<string, object>();
                data[section] = sectionDict;
            }
            sectionDict[levelName] = levelData;
        }

        /// <summary>
        /// Deletes a level by its name from a specific section and renumbers all remaining levels sequentially.
        /// Example: Deleting "Level 2" from Level 1,2,3,4 → becomes Level 1,2,3 (original 3 and 4 shift down).
        /// </summary>
        /// <param name="data">The full dictionary loaded from JSON</param>
        /// <param name="section">Section name: "Custom", "Training", "Bank", etc.</param>
        /// <param name="levelName">The exact name of the level to delete (e.g. "Level 2")</param>
        public static void DeleteLevelFromSection(
            Dictionary<string, object> data,
            string section,
            string levelName)
        {
            if (!data.TryGetValue(section, out object sectionObj) ||
                sectionObj is not Dictionary<string, object> sectionDict)
            {
                return;
            }
            if (!sectionDict.ContainsKey(levelName))
                return;
            var levels = new List<KeyValuePair<int, object>>();

            foreach (var kvp in sectionDict)
            {
                if (kvp.Key.StartsWith("Level ", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(kvp.Key.Substring(6).Trim(), out int levelNum))
                    {
                        levels.Add(new KeyValuePair<int, object>(levelNum, kvp.Value));
                    }
                }
            }
            levels.RemoveAll(l => $"Level {l.Key}" == levelName);
            sectionDict.Clear();

            int newNumber = 1;
            foreach (var level in levels.OrderBy(l => l.Key))
            {
                sectionDict[$"Level {newNumber}"] = level.Value;
                newNumber++;
            }
        }

        /// <summary>
        /// Writes the given dictionary (and all its nested objects/arrays) back to a JSON file.
        /// This is the counterpart to <see cref="ReadLevelData"/> and preserves the exact same structure
        /// (Dictionary<string, object> for objects, List<object> for arrays, and native primitives).
        /// </summary>
        /// <param name="filePath">The path to the JSON file to create/overwrite.</param>
        /// <param name="data">The dictionary to serialize (must come from ReadLevelData or match its structure).</param>
        public static void WriteJsonFile(Dictionary<string, object> data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };
            string savePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads", "AkimboAce", "LevelData.json"
            );
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            if (!File.Exists(savePath))
                File.WriteAllText(savePath, "[]");
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(savePath, jsonString);
        }
        /// <summary>
        /// Checks if target angle is between two angles.
        /// </summary>
        /// <param name="target">The angle to check</param>
        /// <param name="start">First angle of range</param>
        /// <param name="end">Second angle of range</param>
        /// <returns></returns>
        public static bool IsAngleBetween(double target, double start, double end)
        {
            target = (target % MathF.Tau + MathF.Tau) % MathF.Tau;
            start = (start % MathF.Tau + MathF.Tau) % MathF.Tau;
            end = (end % MathF.Tau + MathF.Tau) % MathF.Tau;
            if (start <= end) return target >= start && target <= end;
            else return target >= start || target <= end;
        }

        /// <summary>
        /// Calculates a Vector2 based on the angle and magnitude. Useful for moving an object based on an angle.
        /// </summary>
        /// <param name="angle">The direction to move towards.</param>
        /// <param name="magnitude">The amount of movement to move.</param>
        /// <returns>A Vector2 of the amount of change in position.</returns>
        public static Vector2 Move(float angle, float magnitude)
        {
            return new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * magnitude;
        }

        /// <summary>
        /// Returns the angle between two vectors.
        /// </summary>
        /// <param name="v1">The first vector.</param>
        /// <param name="v2">The second vector to project to.</param>
        /// <returns>The angle (in radians).</returns>
        public static float GetRotation(Vector2 v1, Vector2 v2)
        {
            return MathF.Atan2(v2.Y - v1.Y, v2.X - v1.X);
        }
    }
    /// <summary>
    /// Represents a circle defined by floating-point coordinates and radius.
    /// </summary>
    public struct CircleF
    {
        public Vector2 Center;
        public float Radius;
        public CircleF(Vector2 center, float radius)
        {
            Center = center;
            Radius = radius;
        }
        /// <summary>
        /// Checks if two circles are colliding
        /// </summary>
        /// <param name="circle">Circle to compare against</param>
        /// <returns>Returns true if colliding, false otherwsie</returns>
        public bool Intersects(CircleF circle)
        {
            float dx = circle.Center.X - Center.X;
            float dy = circle.Center.Y - Center.Y;
            float radiusSum = Radius + circle.Radius;
            return (dx * dx + dy * dy) <= radiusSum * radiusSum;
        }
        /// <summary>
        /// Returns resultant force of two colliding circles
        /// </summary>
        /// <param name="a">Circle to check</param>
        /// <param name="b">Circle to check</param>
        /// <returns>The resultant X and Y force in addition to a torque</returns>
        public static Vector3 Intersect(CircleF a, CircleF b)
        {
            if (!a.Intersects(b))
                return Vector3.Zero;
            Vector2 delta = b.Center - a.Center;
            float distance = delta.Length();
            if (distance == 0)
                delta = new Vector2(0, -1);
            else
                delta /= distance;
            float penetration = (a.Radius + b.Radius) - distance;
            Vector2 force = delta * penetration;
            return new Vector3(force.X, force.Y, 0);
        }
        /// <summary>
        /// Checks to find the point of intersection of two colliding circles.
        /// </summary>
        /// <param name="a">First circle to check</param>
        /// <param name="b">Second circle to check</param>
        /// <param name="point">The resultant Vector2 point of intersection</param>
        /// <returns>Returns if the circles are colliding or not.</returns>
        public static bool TryGetPOI(CircleF a, CircleF b, out Vector2 point)
        {
            point = Vector2.Zero;
            Vector2 d = b.Center - a.Center;
            float dist = d.Length();
            if (dist == 0 || dist > a.Radius + b.Radius) return false;
            d /= dist;
            float aDist = (a.Radius * a.Radius - b.Radius * b.Radius + dist * dist) / (2 * dist);
            Vector2 mid = a.Center + d * aDist;
            point = mid;
            return true;
        }
    }
    /// <summary>
    /// Represents a rectangle defined by floating-point coordinates and dimensions.
    /// </summary>
    /// <remarks>RectangleF provides properties and methods for working with rectangles in a two-dimensional
    /// plane using single-precision floating-point values. It is commonly used in graphics, geometry, and layout
    /// calculations where fractional coordinates are required. The structure supports equality comparison and
    /// intersection operations. All fields and properties are expressed in the same coordinate system, with X and Y
    /// specifying the top-left corner, and Width and Height specifying the size. RectangleF is a value type and is
    /// immutable when using its properties and methods, except for direct field assignment.</remarks>
    public struct RectangleF : IEquatable<RectangleF>
    {
        [DataMember]
        public float X;
        [DataMember]
        public float Y;
        [DataMember]
        public float Rotation;
        [DataMember]
        public float Width;
        [DataMember]
        public float Height;
        private Vector2 RotatePoint(Vector2 point, float rotation)
        {
            float cos = MathF.Cos(rotation);
            float sin = MathF.Sin(rotation);
            return new Vector2(point.X * cos - point.Y * sin, point.X * sin + point.Y * cos);
        }
        private Vector2[] GetCorners()
        {
            float halfW = Width / 2f;
            float halfH = Height / 2f;
            Vector2[] localCorners = new Vector2[]
            {
                new Vector2(-halfW, -halfH),
                new Vector2( halfW, -halfH),
                new Vector2( halfW,  halfH),
                new Vector2(-halfW,  halfH)
            };
            Vector2[] worldCorners = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                var rotated = RotatePoint(localCorners[i], Rotation);
                worldCorners[i] = rotated + Center;
            }
            return worldCorners;
        }
        /// <summary>
        /// Gets the coordinates of the top-left corner of the shape.
        /// </summary>
        public Vector2 TopLeft { get => GetCorners()[0]; }
        /// <summary>
        /// Gets the coordinates of the top-right corner of the shape.
        /// </summary>
        public Vector2 TopRight { get => GetCorners()[1]; }
        /// <summary>
        /// Gets the coordinates of the bottom-right corner of the shape.
        /// </summary>
        public Vector2 BottomRight { get => GetCorners()[2]; }
        /// <summary>
        /// Gets the coordinates of the bottom-left corner of the shape.
        /// </summary>
        public Vector2 BottomLeft { get => GetCorners()[3]; }

        public float Left => X;
        public float Right => X + Width;
        public float Top => Y;
        public float Bottom => Y + Height;
        public float HypotenuseDistance { get => MathF.Sqrt(Width * Width + Height * Height); }
        public Vector2 Location { get => new Vector2(X, Y); set { X = value.X; Y = value.Y; } }
        public Vector2 Size { get => new Vector2(Width, Height); set { Width = value.X; Height = value.Y; } }
        public Vector2 Center => new Vector2(X + (Width / 2), Y + (Height / 2));

        /// <summary>
        /// Initializes a new instance of the RectangleF structure with the specified location and size.
        /// </summary>
        /// <param name="x">The x-coordinate of the upper-left corner.</param>
        /// <param name="y">The y-coordinate of the upper-left corner.</param>
        /// <param name="width">The width of the rectangle.</param>
        /// <param name="height">The height of the rectangle.</param>
        public RectangleF(float x, float y, float width, float height)
        {
            this.X = x;
            this.Y = y;
            this.Width = width;
            this.Height = height;
            this.Rotation = 0;
        }
        /// <summary>
        /// Initializes a new instance of the RectangleF structure with the specified location and size.
        /// </summary>
        /// <param name="Location">The top-left corner of the rectangle.</param>
        /// <param name="Size">The size of the rectangle.</param>
        public RectangleF(Vector2 Location, Vector2 Size)
        {
            this.X = Location.X;
            this.Y = Location.Y;
            this.Width = Size.X;
            this.Height = Size.Y;
            this.Rotation = 0;
        }
        /// <summary>
        /// Initializes a new instance of the RectangleF structure with the specified position, size, and rotation.
        /// </summary>
        /// <param name="x">The x-coordinate of the rectangle's upper-left corner.</param>
        /// <param name="y">The y-coordinate of the rectangle's upper-left corner.</param>
        /// <param name="width">The width of the rectangle.</param>
        /// <param name="height">The height of the rectangle.</param>
        /// <param name="rotation">The rotation angle of the rectangle, in radians.</param>
        public RectangleF(float x, float y, float width, float height, float rotation)
        {
            this.X = x;
            this.Y = y;
            this.Width = width;
            this.Height = height;
            this.Rotation = rotation;
        }
        /// <summary>
        /// Initializes a new instance of the RectangleF structure with the specified location, size, and rotation.
        /// </summary>
        /// <param name="Location">The coordinates of the upper-left corner.</param>
        /// <param name="Size">The width and height as a Vector2.</param>
        /// <param name="rotation">The rotation angle in degrees.</param>
        public RectangleF(Vector2 Location, Vector2 Size, float rotation)
        {
            this.X = Location.X;
            this.Y = Location.Y;
            this.Width = Size.X;
            this.Height = Size.Y;
            this.Rotation = rotation;
        }
        public Rectangle toRectangleI()
        {
            return new Rectangle((int)X, (int)Y, (int)Width, (int)Height);
        }
        public bool Contains(Vector2 position)
        {
            return Intersects(new RectangleF(new Vector2(position.X, position.Y), new Vector2(1.0f, 1.0f), 0.0f));
        }
        public bool Contains(float x, float y)
        {
            return Intersects(new RectangleF(new Vector2(x, y), new Vector2(1.0f, 1.0f), 0.0f));
        }
        /// <summary>
        /// Checks to get the point of intersection between a colliding rectangle and circle
        /// </summary>
        /// <param name="rect">The rectangle to check</param>
        /// <param name="circle">The circle to check</param>
        /// <param name="point">The resultant point of intersection</param>
        /// <returns>True if the rectangle and circle are colliding; false otherwise.</returns>
        public static bool TryGetPOI(RectangleF rect, CircleF circle, out Vector2 point)
        {
            point = Vector2.Zero;
            if (!rect.Intersects(circle)) return false;
            Vector2 localCenter = circle.Center - rect.Center;
            float cos = MathF.Cos(-rect.Rotation);
            float sin = MathF.Sin(-rect.Rotation);
            localCenter = new Vector2(localCenter.X * cos - localCenter.Y * sin, localCenter.X * sin + localCenter.Y * cos);
            float halfW = rect.Width / 2f;
            float halfH = rect.Height / 2f;
            float closestX = Math.Clamp(localCenter.X, -halfW, halfW);
            float closestY = Math.Clamp(localCenter.Y, -halfH, halfH);
            Vector2 localPoint = new Vector2(closestX, closestY);
            float cos2 = MathF.Cos(rect.Rotation);
            float sin2 = MathF.Sin(rect.Rotation);
            point = rect.Center + new Vector2(localPoint.X * cos2 - localPoint.Y * sin2, localPoint.X * sin2 + localPoint.Y * cos2);
            return true;
        }
        /// <summary>
        /// Checks to find the point of intersection between two rectangles.
        /// </summary>
        /// <param name="a">The first rectangle to check</param>
        /// <param name="b">The second rectangle to check</param>
        /// <param name="point">The resultant point of intersection</param>
        /// <returns>True if there is a point of intersection, false otherwise.</returns>
        public static bool TryGetPOI(RectangleF a, RectangleF b, out Vector2 point)
        {
            point = Vector2.Zero;
            if (!a.Intersects(b)) return false;
            List<Vector2> points = new List<Vector2>();
            Vector2[] aCorners = { a.TopLeft, a.TopRight, a.BottomRight, a.BottomLeft };
            Vector2[] bCorners = { b.TopLeft, b.TopRight, b.BottomRight, b.BottomLeft };
            foreach (var p in aCorners) if (b.Contains(p.X, p.Y)) points.Add(p);
            foreach (var p in bCorners) if (a.Contains(p.X, p.Y)) points.Add(p);
            for (int i = 0; i < 4; i++)
            {
                Vector2 a1 = aCorners[i];
                Vector2 a2 = aCorners[(i + 1) % 4];
                for (int j = 0; j < 4; j++)
                {
                    Vector2 b1 = bCorners[j];
                    Vector2 b2 = bCorners[(j + 1) % 4];
                    if (LineIntersect(a1, a2, b1, b2, out Vector2 ip)) points.Add(ip);
                }
            }
            if (points.Count == 0) return false;
            Vector2 sum = Vector2.Zero;
            foreach (var p in points) sum += p;
            point = sum / points.Count;
            return true;
        }
        private static bool LineIntersect(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, out Vector2 intersection)
        {
            intersection = Vector2.Zero;
            float d = (p1.X - p2.X) * (p3.Y - p4.Y) - (p1.Y - p2.Y) * (p3.X - p4.X);
            if (d == 0) return false;
            float t = ((p1.X - p3.X) * (p3.Y - p4.Y) - (p1.Y - p3.Y) * (p3.X - p4.X)) / d;
            float u = ((p1.X - p3.X) * (p1.Y - p2.Y) - (p1.Y - p3.Y) * (p1.X - p2.X)) / d;
            if (t >= 0 && t <= 1 && u >= 0 && u <= 1)
            {
                intersection = p1 + t * (p2 - p1);
                return true;
            }
            return false;
        }
        /// <summary>
        /// Determines whether this rectangle overlaps with the specified rectangle using the Separating Axis Theorem.
        /// </summary>
        /// <param name="other">The rectangle to test for overlap with this instance.</param>
        /// <returns>true if the rectangles overlap; otherwise, false.</returns>
        public bool Intersects(RectangleF other)
        {
            Vector2[] axes = GetAxes(this)
                .Concat(GetAxes(other))
                .ToArray();

            foreach (var axis in axes)
            {
                if (!IsOverlappingOnAxis(axis, this, other))
                    return false;
            }

            return true;
        }
        private static Vector2 Normalize(Vector2 v)
        {
            float length = MathF.Sqrt(v.X * v.X + v.Y * v.Y);
            return new Vector2(v.X / length, v.Y / length);
        }
        private static Vector2[] GetAxes(RectangleF rect)
        {
            Vector2[] corners = rect.GetCorners();

            Vector2 edge1 = corners[1] - corners[0];
            Vector2 edge2 = corners[3] - corners[0];

            return new Vector2[]
            {
                Normalize(new Vector2(-edge1.Y, edge1.X)),
                Normalize(new Vector2(-edge2.Y, edge2.X))
            };
        }
        private static bool IsOverlappingOnAxis(Vector2 axis, RectangleF rectA, RectangleF rectB)
        {
            var projA = GetProjectionRange(axis, rectA);
            var projB = GetProjectionRange(axis, rectB);
            return projA.max >= projB.min && projB.max >= projA.min;
        }

        private static (float min, float max) GetProjectionRange(Vector2 axis, RectangleF rect)
        {
            Vector2[] corners = { rect.TopLeft, rect.TopRight, rect.BottomLeft, rect.BottomRight };
            float min = Vector2.Dot(axis, corners[0]);
            float max = min;
            for (int i = 1; i < corners.Length; i++)
            {
                float projection = Vector2.Dot(axis, corners[i]);
                if (projection < min) min = projection;
                if (projection > max) max = projection;
            }
            return (min, max);
        }
        /// <summary>
        /// Calculates the intersection distances values of two rectangles
        /// </summary>
        /// <param name="current">The first rectangle to test for intersection.</param>
        /// <param name="value1">The second rectangle to test for intersection.</param>
        /// <returns>A <see cref="Vector3"/> representing an X and Y force with an additional rotational force</returns>
        public static Vector3 Intersect(RectangleF current, RectangleF value)
        {
            Vector2[] axes = GetAxes(current).Concat(GetAxes(value)).ToArray();
            float smallestOverlap = float.MaxValue;
            Vector2 smallestAxis = Vector2.Zero;
            foreach (var axis in axes)
            {
                Vector2 normAxis = Normalize(axis);
                var projA = GetProjectionRange(normAxis, current);
                var projB = GetProjectionRange(normAxis, value);

                if (projA.max < projB.min || projB.max < projA.min)
                {
                    return Vector3.Zero;
                }
                float overlap = MathF.Min(projA.max, projB.max) -
                                MathF.Max(projA.min, projB.min);

                if (overlap < smallestOverlap)
                {
                    smallestOverlap = overlap;
                    smallestAxis = normAxis;
                }
            }
            Vector2 direction = value.Center - current.Center;
            if (direction.LengthSquared() > 0)
                direction = Vector2.Normalize(direction);
            else
                direction = smallestAxis;
            Vector2 force = direction * smallestOverlap;
            if (!TryGetPOI(current, value, out Vector2 contact))
                contact = value.Center;

            Vector2 r = contact - current.Center;
            float torque = r.X * force.Y - r.Y * force.X;
            float inertia = MathF.Max(current.Width, current.Height);
            torque /= inertia;
            torque *= 2.25f;
            return new Vector3(force.X, force.Y, torque);
        }
        public bool Equals(RectangleF other)
        {
            return ((this.X == other.X) && (this.Y == other.Y) &&
                    (this.Width == other.Width) && (this.Height == other.Height));
        }


        /// <summary>
        /// Returns a new RectangleF whose position and size are scaled by the specified scalar value.
        /// </summary>
        /// <param name="rect">The RectangleF structure to scale.</param>
        /// <param name="scalar">The multiplier applied to the X, Y, Width, and Height components of the rectangle.</param>
        /// <returns>A RectangleF whose X, Y, Width, and Height are each multiplied by the specified scalar value.</returns>
        public static RectangleF operator *(RectangleF rect, float scalar)
        {
            return new RectangleF(rect.X * scalar, rect.Y * scalar, rect.Width * scalar, rect.Height * scalar);
        }
        /// <summary>
        /// Checks if Rectangle collides with Circle
        /// </summary>
        /// <param name="circle">Circle to test collision</param>
        /// <returns>Returns true if interesecting false otherwise</returns>
        public bool Intersects(CircleF circle)
        {
            Vector2 localCenter = circle.Center - Center;
            float cos = MathF.Cos(-Rotation);
            float sin = MathF.Sin(-Rotation);
            localCenter = new Vector2(
                localCenter.X * cos - localCenter.Y * sin,
                localCenter.X * sin + localCenter.Y * cos
            );
            float halfW = Width / 2f;
            float halfH = Height / 2f;
            float closestX = Math.Clamp(localCenter.X, -halfW, halfW);
            float closestY = Math.Clamp(localCenter.Y, -halfH, halfH);
            float dx = localCenter.X - closestX;
            float dy = localCenter.Y - closestY;
            return (dx * dx + dy * dy) <= circle.Radius * circle.Radius;
        }
        /// <summary>
        /// Gets the resultant force vector of a collision between circle and rect
        /// </summary>
        /// <param name="rect">Rectangle to test collision</param>
        /// <param name="circle">Circle to test collision</param>
        /// <returns></returns>
        public static Vector3 Intersect(RectangleF rect, CircleF circle)
        {
            if (!rect.Intersects(circle))
                return Vector3.Zero;
            Vector2 localCenter = circle.Center - rect.Center;
            float cos = MathF.Cos(-rect.Rotation);
            float sin = MathF.Sin(-rect.Rotation);
            localCenter = new Vector2(
                localCenter.X * cos - localCenter.Y * sin,
                localCenter.X * sin + localCenter.Y * cos
            );
            float halfW = rect.Width / 2f;
            float halfH = rect.Height / 2f;
            float closestX = Math.Clamp(localCenter.X, -halfW, halfW);
            float closestY = Math.Clamp(localCenter.Y, -halfH, halfH);
            Vector2 closestPoint = new Vector2(closestX, closestY);
            Vector2 difference = localCenter - closestPoint;
            float distance = difference.Length();
            if (distance == 0)
                difference = new Vector2(0, -1);
            else
                difference /= distance;
            float penetration = circle.Radius - distance;
            float cos2 = MathF.Cos(rect.Rotation);
            float sin2 = MathF.Sin(rect.Rotation);
            Vector2 worldNormal = new Vector2(
                difference.X * cos2 - difference.Y * sin2,
                difference.X * sin2 + difference.Y * cos2
            );
            Vector2 force = worldNormal * penetration;
            Vector2 collisionPointWorld = rect.Center + new Vector2(
                closestPoint.X * cos2 - closestPoint.Y * sin2,
                closestPoint.X * sin2 + closestPoint.Y * cos2
            );
            Vector2 r = collisionPointWorld - rect.Center;
            float torque = r.X * force.Y - r.Y * force.X;
            float inertia = MathF.Max(rect.Width, rect.Height);
            torque /= inertia;
            return new Vector3(force.X, force.Y, torque);
        }
    }
    public static class DebugDraw
    {
        public static void DrawCircle(SpriteBatch spriteBatch, Texture2D pixel, CircleF circle, Color color, float layer = 2f, int segments = 32)
        {
            float increment = MathF.Tau / segments;
            Vector2 prev = circle.Center + new Vector2(MathF.Cos(0), MathF.Sin(0)) * circle.Radius;
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * increment;
                Vector2 next = circle.Center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * circle.Radius;
                DrawLine(spriteBatch, pixel, prev, next, color, layer);
                prev = next;
            }
        }
        public static void DrawRectangle(SpriteBatch spriteBatch, Texture2D pixel, RectangleF rect, Color color, float layer = 2f)
        {
            Vector2[] corners = new Vector2[] { rect.TopLeft, rect.TopRight, rect.BottomRight, rect.BottomLeft };
            for (int i = 0; i < 4; i++)
            {
                Vector2 start = corners[i];
                Vector2 end = corners[(i + 1) % 4];
                DrawLine(spriteBatch, pixel, start, end, color, layer);
            }
        }
        public static void DrawLine(SpriteBatch spriteBatch, Texture2D pixel, Vector2 start, Vector2 end, Color color, float thickness, float layer = 2f)
        {
            Vector2 edge = end - start;
            float angle = MathF.Atan2(edge.Y, edge.X);
            spriteBatch.Draw(pixel, start, null, color, angle, Vector2.Zero, new Vector2(edge.Length(), thickness), SpriteEffects.None, layer);
        }
    }
}