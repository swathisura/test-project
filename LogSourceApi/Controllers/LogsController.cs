using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace LogSourceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        // Full read access to everything on D:\
        private static readonly string[] AllowedRootPaths = new[]
        {
            @"D:\"
        };




        //    [HttpGet("logs")]
        //    public async Task<IActionResult> GetLogs(
        //[FromQuery] string filePath = "D:\\logs\\ERPAPIPLOGGERSLIVE\\application-20260210.json",
        //[FromQuery] string? search = null,
        //[FromQuery] string? level = null,
        //[FromQuery] TimeSpan? fromTime = null,
        //[FromQuery] TimeSpan? toTime = null,
        //[FromQuery] int page = 1,
        //[FromQuery] int pageSize = 50)
        //    {
        //        try
        //        {
        //            if (!System.IO.File.Exists(filePath))
        //                return NotFound(new { error = "File not found" });

        //            var fileInfo = new FileInfo(filePath);
        //            var cacheKey = $"logs_{filePath}_{fileInfo.LastWriteTimeUtc.Ticks}";
        //            var memoryCache = HttpContext.RequestServices.GetRequiredService<IMemoryCache>();

        //            // Try to get cached logs
        //            if (!memoryCache.TryGetValue(cacheKey, out List<dynamic>? cachedLogs))
        //            {
        //                // Read and parse entire file
        //                var logs = new List<dynamic>();

        //                using var reader = new StreamReader(filePath);
        //                while (!reader.EndOfStream)
        //                {
        //                    var line = await reader.ReadLineAsync();
        //                    if (string.IsNullOrWhiteSpace(line)) continue;

        //                    try
        //                    {
        //                        using var doc = JsonDocument.Parse(line);
        //                        var root = doc.RootElement;

        //                        var timestampStr = root.TryGetProperty("Timestamp", out var ts) ? ts.GetString() : null;
        //                        var levelStr = root.TryGetProperty("Level", out var lv) ? lv.GetString() : null;
        //                        var messageStr = root.TryGetProperty("RenderedMessage", out var msg) ? msg.GetString() : null;
        //                        var exceptionStr = root.TryGetProperty("Exception", out var ex) ? ex.GetString() : null;

        //                        string sourceInfo = null;
        //                        if (root.TryGetProperty("Properties", out var props))
        //                        {
        //                            // Try to get ActionName first (this is what's in your logs)
        //                            var actionName = props.TryGetProperty("ActionName", out var an) ? an.GetString() : null;

        //                            if (!string.IsNullOrEmpty(actionName))
        //                            {
        //                                // Parse ActionName which contains "Controller.Method"
        //                                // Example: "ERP_API.Controllers.AcademicsController.MentorStudentInformation (ERP_API)"
        //                                var actionParts = actionName.Split('.');
        //                                if (actionParts.Length >= 2)
        //                                {
        //                                    var controller = actionParts[^2]; // Gets "AcademicsController"
        //                                    var method = actionParts[^1].Split(' ')[0]; // Gets "MentorStudentInformation"

        //                                    // Clean up controller name (remove "Controller" suffix)
        //                                    if (controller.EndsWith("Controller"))
        //                                        controller = controller.Substring(0, controller.Length - 10);

        //                                    sourceInfo = $"{controller}Controller.{method}";
        //                                }
        //                            }

        //                            // If no ActionName, try the original properties
        //                            if (string.IsNullOrEmpty(sourceInfo))
        //                            {
        //                                var sourceLine = props.TryGetProperty("SourceLine", out var sl) ? sl.GetInt32().ToString() : null;
        //                                var sourceFile = props.TryGetProperty("SourceFile", out var sf) ? sf.GetString() : null;
        //                                var method = props.TryGetProperty("Method", out var m) ? m.GetString() : null;

        //                                var parts = new List<string>();
        //                                if (!string.IsNullOrEmpty(sourceFile))
        //                                    parts.Add(Path.GetFileName(sourceFile));
        //                                if (!string.IsNullOrEmpty(method))
        //                                    parts.Add(method);
        //                                if (!string.IsNullOrEmpty(sourceLine))
        //                                    parts.Add($"line {sourceLine}");

        //                                sourceInfo = string.Join(" - ", parts);
        //                            }
        //                        }


        //                        DateTime timestamp = DateTime.TryParse(timestampStr, out var dt) ? dt : DateTime.MinValue;

        //                        logs.Add(new
        //                        {
        //                            timestamp = timestamp,
        //                            timeOnly = timestamp.TimeOfDay, // Store time part for filtering
        //                            level = levelStr ?? "",
        //                            message = messageStr ?? "",
        //                            exception = exceptionStr ?? "",
        //                            sourceInfo = sourceInfo, // New field with interpolated source info
        //                            raw = line
        //                        });
        //                    }
        //                    catch { /* Skip invalid JSON */ }
        //                }

        //                // Order once and cache
        //                cachedLogs = logs.OrderByDescending(x => x.timestamp).ToList();

        //                // Cache with file change dependency
        //                var cacheOptions = new MemoryCacheEntryOptions()
        //                    .SetPriority(CacheItemPriority.High)
        //                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));

        //                memoryCache.Set(cacheKey, cachedLogs, cacheOptions);
        //            }

        //            // Apply filters on cached data (super fast)
        //            var filteredLogs = cachedLogs!.AsEnumerable();

        //            // Level filter
        //            if (!string.IsNullOrEmpty(level))
        //            {
        //                filteredLogs = filteredLogs.Where(x =>
        //                    string.Equals(x.level, level, StringComparison.OrdinalIgnoreCase));
        //            }

        //            // Time range filter (only time part, ignore date)
        //            if (fromTime.HasValue)
        //            {
        //                filteredLogs = filteredLogs.Where(x => x.timeOnly >= fromTime.Value);
        //            }
        //            if (toTime.HasValue)
        //            {
        //                filteredLogs = filteredLogs.Where(x => x.timeOnly <= toTime.Value);
        //            }

        //            // Search filter
        //            if (!string.IsNullOrEmpty(search))
        //            {
        //                var searchLower = search.ToLower();
        //                filteredLogs = filteredLogs.Where(x =>
        //                    (x.message?.ToLower().Contains(searchLower) == true) ||
        //                    (x.exception?.ToLower().Contains(searchLower) == true) ||
        //                    (x.level?.ToLower().Contains(searchLower) == true));
        //            }

        //            // Get total count before pagination
        //            var totalCount = filteredLogs.Count();
        //            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        //            // Paginate
        //            var paginatedLogs = filteredLogs
        //                .Skip((page - 1) * pageSize)
        //                .Take(pageSize)
        //                .Select(x => new
        //                {
        //                    timestamp = x.timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
        //                    time = x.timestamp.ToString("HH:mm:ss"),
        //                    level = x.level,
        //                    message = x.message,
        //                    exception = x.exception,
        //                    raw = x.raw ,
        //                    sourceInfo = x.sourceInfo,

        //                });

        //            return Ok(new
        //            {
        //                success = true,
        //                cached = memoryCache.TryGetValue(cacheKey, out _),
        //                fileInfo = new
        //                {
        //                    name = fileInfo.Name,
        //                    path = fileInfo.DirectoryName,
        //                    lastModified = fileInfo.LastWriteTimeUtc,
        //                    size = fileInfo.Length
        //                },
        //                data = paginatedLogs,
        //                pagination = new
        //                {
        //                    currentPage = page,
        //                    pageSize = pageSize,
        //                    totalCount = totalCount,
        //                    totalPages = totalPages,
        //                    hasNext = page < totalPages,
        //                    hasPrevious = page > 1
        //                },
        //                filters = new
        //                {
        //                    search = search,
        //                    level = level,
        //                    fromTime = fromTime?.ToString(@"hh\:mm"),
        //                    toTime = toTime?.ToString(@"hh\:mm")
        //                }
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, new
        //            {
        //                success = false,
        //                error = $"Failed to read logs: {ex.Message}"
        //            });
        //        }
        //    }


        [Authorize]
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs(
    [FromQuery] string filePath = "D:\\logs\\ERPAPIPLOGGERSLIVE\\application-20260210.json",
    [FromQuery] string? search = null,
    [FromQuery] string? level = null,
    [FromQuery] TimeSpan? fromTime = null,
    [FromQuery] TimeSpan? toTime = null,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 50)
        {
            try
            {
                if (!System.IO.File.Exists(filePath))
                    return NotFound(new { error = "File not found" });

                var fileInfo = new FileInfo(filePath);
                var cacheKey = $"logs_{filePath}_{fileInfo.LastWriteTimeUtc.Ticks}";
                var memoryCache = HttpContext.RequestServices.GetRequiredService<IMemoryCache>();

                if (!memoryCache.TryGetValue(cacheKey, out List<dynamic>? cachedLogs))
                {
                    var logs = new List<dynamic>();

                    // 🔥 CRITICAL FIX: FileShare.ReadWrite allows the file to be read while being written
                    using var fileStream = new FileStream(filePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite); // This is the magic setting!

                    using var reader = new StreamReader(fileStream);

                    while (!reader.EndOfStream)
                    {
                        var line = await reader.ReadLineAsync();
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        try
                        {
                            using var doc = JsonDocument.Parse(line);
                            var root = doc.RootElement;

                            var timestampStr = root.TryGetProperty("Timestamp", out var ts) ? ts.GetString() : null;
                            var levelStr = root.TryGetProperty("Level", out var lv) ? lv.GetString() : null;
                            var messageStr = root.TryGetProperty("RenderedMessage", out var msg) ? msg.GetString() : null;
                            var exceptionStr = root.TryGetProperty("Exception", out var ex) ? ex.GetString() : null;

                            string sourceInfo = null;
                            if (root.TryGetProperty("Properties", out var props))
                            {
                                var actionName = props.TryGetProperty("ActionName", out var an) ? an.GetString() : null;

                                if (!string.IsNullOrEmpty(actionName))
                                {
                                    var actionParts = actionName.Split('.');
                                    if (actionParts.Length >= 2)
                                    {
                                        var controller = actionParts[^2];
                                        var method = actionParts[^1].Split(' ')[0];

                                        if (controller.EndsWith("Controller"))
                                            controller = controller.Substring(0, controller.Length - 10);

                                        sourceInfo = $"{controller}Controller.{method}";
                                    }
                                }
                            }

                            DateTime timestamp = DateTime.TryParse(timestampStr, out var dt) ? dt : DateTime.MinValue;

                            logs.Add(new
                            {
                                timestamp = timestamp,
                                timeOnly = timestamp.TimeOfDay,
                                level = levelStr ?? "",
                                message = messageStr ?? "",
                                exception = exceptionStr ?? "",
                                sourceInfo = sourceInfo ?? "N/A",
                                raw = line
                            });
                        }
                        catch { /* Skip invalid JSON */ }
                    }

                    cachedLogs = logs.OrderByDescending(x => x.timestamp).ToList();

                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetPriority(CacheItemPriority.High)
                        .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));

                    memoryCache.Set(cacheKey, cachedLogs, cacheOptions);
                }

                // Apply filters
                var filteredLogs = cachedLogs!.AsEnumerable();

                if (!string.IsNullOrEmpty(level))
                    filteredLogs = filteredLogs.Where(x => string.Equals(x.level, level, StringComparison.OrdinalIgnoreCase));

                if (fromTime.HasValue)
                    filteredLogs = filteredLogs.Where(x => x.timeOnly >= fromTime.Value);
                if (toTime.HasValue)
                    filteredLogs = filteredLogs.Where(x => x.timeOnly <= toTime.Value);

                if (!string.IsNullOrEmpty(search))
                {
                    var searchLower = search.ToLower();
                    filteredLogs = filteredLogs.Where(x =>
                        (x.message?.ToLower().Contains(searchLower) == true) ||
                        (x.exception?.ToLower().Contains(searchLower) == true) ||
                        (x.level?.ToLower().Contains(searchLower) == true) ||
                        (x.sourceInfo?.ToLower().Contains(searchLower) == true));
                }

                var totalCount = filteredLogs.Count();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var paginatedLogs = filteredLogs
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new
                    {
                        timestamp = x.timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                        time = x.timestamp.ToString("HH:mm:ss"),
                        level = x.level,
                        message = x.message,
                        exception = x.exception,
                        sourceInfo = x.sourceInfo,
                        raw = x.raw
                    });

                return Ok(new
                {
                    success = true,
                    cached = memoryCache.TryGetValue(cacheKey, out _),
                    fileInfo = new
                    {
                        name = fileInfo.Name,
                        path = fileInfo.DirectoryName,
                        lastModified = fileInfo.LastWriteTimeUtc,
                        size = fileInfo.Length
                    },
                    data = paginatedLogs,
                    pagination = new
                    {
                        currentPage = page,
                        pageSize = pageSize,
                        totalCount = totalCount,
                        totalPages = totalPages,
                        hasNext = page < totalPages,
                        hasPrevious = page > 1
                    },
                    filters = new
                    {
                        search = search,
                        level = level,
                        fromTime = fromTime?.ToString(@"hh\:mm"),
                        toTime = toTime?.ToString(@"hh\:mm")
                    }
                });
            }
            catch (IOException ex) when (ex.Message.Contains("being used by another process"))
            {
                return StatusCode(423, new
                {
                    success = false,
                    error = "Log file is currently being written. Retrying...",
                    retry = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = $"Failed to read logs: {ex.Message}"
                });
            }
        }
    }
}