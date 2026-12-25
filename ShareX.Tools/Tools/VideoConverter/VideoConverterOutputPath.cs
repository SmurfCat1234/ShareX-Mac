#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

namespace ShareX.Tools;

internal static class VideoConverterOutputPath
{
    private static readonly string[] OutputExtensions = { ".mp4", ".m4v", ".mov", ".mkv", ".webm", ".avi", ".gif", ".webp", ".apng", ".png" };

    // A dot in the name is not an extension unless it is a video or animation container, e.g. "clip 03.12.2026-output".
    public static string Get(string outputFolderPath, string outputFileName, string defaultExtension)
    {
        string path = Path.Combine(outputFolderPath, outputFileName);
        string extension = Path.GetExtension(outputFileName);

        if (OutputExtensions.Any(x => x.Equals(extension, StringComparison.OrdinalIgnoreCase)))
        {
            return path;
        }

        return path.TrimEnd('.') + "." + defaultExtension.TrimStart('.');
    }
}
