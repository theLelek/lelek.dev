using lelek.dev.Models;
using Markdig;
using Markdig.Extensions.Yaml;
using Markdig.Syntax;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace lelek.dev.Services;

/// <summary>
/// Loads every Content/posts/*.md file once at startup, renders it to HTML and keeps it in memory.
/// The file name (without .md) is the post's slug / URL.
/// </summary>
public class PostService {
    private const string PostsDirectory = "Content/posts";

    private readonly Dictionary<string, Post> _postsBySlug;

    public IReadOnlyList<PostSummary> All { get; }

    /// <summary>The /whoami page, loaded from Content/whoami.md (null if the file doesn't exist).</summary>
    public Post? Whoami { get; }

    public PostService(IWebHostEnvironment env) {
        var pipeline = new MarkdownPipelineBuilder()
            .UseYamlFrontMatter()
            .UseAdvancedExtensions()
            .Build();

        var yaml = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var directory = Path.Combine(env.ContentRootPath, PostsDirectory);
        var files = Directory.Exists(directory)
            ? Directory.EnumerateFiles(directory, "*.md")
            : [];

        _postsBySlug = files
            .Select(file => Load(file, pipeline, yaml))
            .Where(post => env.IsDevelopment() || !post.IsDraft)
            .ToDictionary(post => post.Post.Summary.Slug, post => post.Post, StringComparer.OrdinalIgnoreCase);

        All = _postsBySlug.Values
            .Select(post => post.Summary)
            .OrderByDescending(summary => summary.Date)
            .ToList();

        var whoamiFile = Path.Combine(env.ContentRootPath, "Content", "whoami.md");
        if (File.Exists(whoamiFile)) {
            Whoami = Load(whoamiFile, pipeline, yaml).Post;
        }
    }

    public Post? Get(string slug) => _postsBySlug.GetValueOrDefault(slug);

    private static (Post Post, bool IsDraft) Load(string file, MarkdownPipeline pipeline, IDeserializer yaml) {
        var slug = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
        var markdown = File.ReadAllText(file);
        var document = Markdown.Parse(markdown, pipeline);

        var frontMatterBlock = document.Descendants<YamlFrontMatterBlock>().FirstOrDefault()
            ?? throw new InvalidOperationException($"Post '{file}' is missing its front matter block (--- ... ---).");

        // the block's span includes the --- fences; strip them before handing it to YamlDotNet
        var frontMatterYaml = markdown
            .Substring(frontMatterBlock.Span.Start, frontMatterBlock.Span.Length)
            .Trim()
            .Trim('-');
        var frontMatter = yaml.Deserialize<FrontMatter?>(frontMatterYaml) ?? new FrontMatter();

        if (string.IsNullOrWhiteSpace(frontMatter.Title)) {
            throw new InvalidOperationException($"Post '{file}' needs a 'title' in its front matter.");
        }
        if (frontMatter.Date is null) {
            throw new InvalidOperationException($"Post '{file}' needs a 'date' (yyyy-MM-dd) in its front matter.");
        }

        var summary = new PostSummary(
            frontMatter.Title,
            slug,
            DateOnly.FromDateTime(frontMatter.Date.Value),
            frontMatter.Description ?? "",
            frontMatter.Tags ?? []);

        // the front matter block is not rendered by Markdig, so this only outputs the post body
        var html = document.ToHtml(pipeline);

        return (new Post(summary, html), frontMatter.Draft);
    }

    private class FrontMatter {
        public string? Title { get; set; }
        public DateTime? Date { get; set; }
        public string? Description { get; set; }
        public List<string>? Tags { get; set; }
        public bool Draft { get; set; }
    }
}
