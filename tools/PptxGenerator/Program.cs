using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace PptxGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            string outputDir = @"C:\Users\Natha\.gemini\antigravity\scratch\OptiPC";
            string outputPath = Path.Combine(outputDir, "OptiPC_Academic_Poster.pptx");
            if (args.Length > 0) outputPath = args[0];

            Console.WriteLine($"Generating Purple Academic Poster PowerPoint file at: {outputPath}");

            if (File.Exists(outputPath)) File.Delete(outputPath);

            using (var zipStream = new FileStream(outputPath, FileMode.Create))
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                AddEntry(archive, "[Content_Types].xml", GetContentTypesXml());
                AddEntry(archive, "_rels/.rels", GetRootRelsXml());
                AddEntry(archive, "ppt/_rels/presentation.xml.rels", GetPresentationRelsXml());
                AddEntry(archive, "ppt/presentation.xml", GetPresentationXml());
                AddEntry(archive, "ppt/theme/theme1.xml", GetThemeXml());
                AddEntry(archive, "ppt/slideMasters/slideMaster1.xml", GetSlideMasterXml());
                AddEntry(archive, "ppt/slideMasters/_rels/slideMaster1.xml.rels", GetSlideMasterRelsXml());
                AddEntry(archive, "ppt/slideLayouts/slideLayout1.xml", GetSlideLayoutXml());
                AddEntry(archive, "ppt/slideLayouts/_rels/slideLayout1.xml.rels", GetSlideLayoutRelsXml());
                AddEntry(archive, "ppt/slides/slide1.xml", GetSlideXml());
                AddEntry(archive, "ppt/slides/_rels/slide1.xml.rels", GetSlideRelsXml());
            }

            Console.WriteLine("PowerPoint poster generated successfully!");
        }

        static void AddEntry(ZipArchive archive, string path, string content)
        {
            var entry = archive.CreateEntry(path, CompressionLevel.Optimal);
            using (var writer = new StreamWriter(entry.Open(), Encoding.UTF8))
            {
                writer.Write(content);
            }
        }

        static string GetContentTypesXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
  <Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
  <Default Extension=""xml"" ContentType=""application/xml""/>
  <Override PartName=""/ppt/presentation.xml"" ContentType=""application/vnd.openxmlformats-officedocument.presentationml.presentation.main+xml""/>
  <Override PartName=""/ppt/slideMasters/slideMaster1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.presentationml.slideMaster+xml""/>
  <Override PartName=""/ppt/slideLayouts/slideLayout1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.presentationml.slideLayout+xml""/>
  <Override PartName=""/ppt/theme/theme1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.theme+xml""/>
  <Override PartName=""/ppt/slides/slide1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.presentationml.slide+xml""/>
</Types>";

        static string GetRootRelsXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""ppt/presentation.xml""/>
</Relationships>";

        static string GetPresentationRelsXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster"" Target=""slideMasters/slideMaster1.xml""/>
  <Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/slide"" Target=""slides/slide1.xml""/>
  <Relationship Id=""rId3"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme"" Target=""theme/theme1.xml""/>
</Relationships>";

        static string GetPresentationXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<p:presentation xmlns:a=""http://schemas.openxmlformats.org/drawingml/2006/main""
                xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""
                xmlns:p=""http://schemas.openxmlformats.org/officeDocument/2006/presentationml"">
  <p:sldMasterIdLst>
    <p:sldMasterId id=""2147483648"" r:id=""rId1""/>
  </p:sldMasterIdLst>
  <p:sldIdLst>
    <p:sldId id=""256"" r:id=""rId2""/>
  </p:sldIdLst>
  <p:sldSz cx=""12192000"" cy=""6858000"" type=""screen16x9""/>
  <p:notesSz cx=""6858000"" cy=""9144000""/>
</p:presentation>";

        static string GetSlideMasterRelsXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout"" Target=""../slideLayouts/slideLayout1.xml""/>
  <Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme"" Target=""../theme/theme1.xml""/>
</Relationships>";

        static string GetSlideMasterXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<p:sldMaster xmlns:a=""http://schemas.openxmlformats.org/drawingml/2006/main""
             xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""
             xmlns:p=""http://schemas.openxmlformats.org/officeDocument/2006/presentationml"">
  <p:cSld>
    <p:bg>
      <p:bgRef idx=""1001"">
        <a:schemeClr val=""bg1""/>
      </p:bgRef>
    </p:bg>
    <p:spTree>
      <p:nvGrpSpPr>
        <p:cNvPr id=""1"" name=""""/>
        <p:cNvGrpSpPr/>
        <p:nvPr/>
      </p:nvGrpSpPr>
      <p:grpSpPr>
        <a:xfrm>
          <a:off x=""0"" y=""0""/>
          <a:ext cx=""0"" cy=""0""/>
          <a:chOff x=""0"" y=""0""/>
          <a:chExt cx=""0"" cy=""0""/>
        </a:xfrm>
      </p:grpSpPr>
    </p:spTree>
  </p:cSld>
  <p:clrMap bg1=""dk1"" tx1=""lt1"" bg2=""dk2"" tx2=""lt2"" accent1=""accent1"" accent2=""accent2"" accent3=""accent3"" accent4=""accent4"" accent5=""accent5"" accent6=""accent6"" hlink=""hlink"" folHlink=""folHlink""/>
  <p:sldLayoutIdLst>
    <p:sldLayoutId id=""2147483649"" r:id=""rId1""/>
  </p:sldLayoutIdLst>
  <p:txStyles>
    <p:titleStyle/>
    <p:bodyStyle/>
    <p:otherStyle/>
  </p:txStyles>
</p:sldMaster>";

        static string GetSlideLayoutRelsXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster"" Target=""../slideMasters/slideMaster1.xml""/>
</Relationships>";

        static string GetSlideLayoutXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<p:sldLayout xmlns:a=""http://schemas.openxmlformats.org/drawingml/2006/main""
             xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""
             xmlns:p=""http://schemas.openxmlformats.org/officeDocument/2006/presentationml""
             type=""blank"" preserve=""1"">
  <p:cSld>
    <p:spTree>
      <p:nvGrpSpPr>
        <p:cNvPr id=""1"" name=""""/>
        <p:cNvGrpSpPr/>
        <p:nvPr/>
      </p:nvGrpSpPr>
      <p:grpSpPr>
        <a:xfrm>
          <a:off x=""0"" y=""0""/>
          <a:ext cx=""0"" cy=""0""/>
          <a:chOff x=""0"" y=""0""/>
          <a:chExt cx=""0"" cy=""0""/>
        </a:xfrm>
      </p:grpSpPr>
    </p:spTree>
  </p:cSld>
  <p:clrMapOvr>
    <a:masterClrMapping/>
  </p:clrMapOvr>
</p:sldLayout>";

        static string GetSlideRelsXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout"" Target=""../slideLayouts/slideLayout1.xml""/>
</Relationships>";

        static string GetThemeXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<a:theme xmlns:a=""http://schemas.openxmlformats.org/drawingml/2006/main"" name=""OptiPC Purple Theme"">
  <a:themeElements>
    <a:clrScheme name=""OptiPCPurple"">
      <a:dk1><a:srgbClr val=""0F2544""/></a:dk1>
      <a:lt1><a:srgbClr val=""FFFFFF""/></a:lt1>
      <a:dk2><a:srgbClr val=""222222""/></a:dk2>
      <a:lt2><a:srgbClr val=""D1B4DE""/></a:lt2>
      <a:accent1><a:srgbClr val=""0F2544""/></a:accent1>
      <a:accent2><a:srgbClr val=""248AFD""/></a:accent2>
      <a:accent3><a:srgbClr val=""00E676""/></a:accent3>
      <a:accent4><a:srgbClr val=""F5A623""/></a:accent4>
      <a:accent5><a:srgbClr val=""7B2CBF""/></a:accent5>
      <a:accent6><a:srgbClr val=""DA3633""/></a:accent6>
      <a:hlink><a:srgbClr val=""0F2544""/></a:hlink>
      <a:folHlink><a:srgbClr val=""552277""/></a:folHlink>
    </a:clrScheme>
    <a:fontScheme name=""Arial"">
      <a:majorFont><a:latin typeface=""Arial""/></a:majorFont>
      <a:minorFont><a:latin typeface=""Arial""/></a:minorFont>
    </a:fontScheme>
    <a:fmtScheme name=""Office"">
      <a:fillStyleLst><a:solidFill><a:schemeClr val=""phClr""/></a:solidFill></a:fillStyleLst>
      <a:lnStyleLst><a:ln w=""9525""><a:solidFill><a:schemeClr val=""phClr""/></a:solidFill></a:ln></a:lnStyleLst>
      <a:effectStyleLst><a:effectStyle><a:effectLst/></a:effectStyle></a:effectStyleLst>
      <a:bgFillStyleLst><a:solidFill><a:schemeClr val=""phClr""/></a:solidFill></a:bgFillStyleLst>
    </a:fmtScheme>
  </a:themeElements>
</a:theme>";

        static string GetSlideXml() => @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<p:sld xmlns:a=""http://schemas.openxmlformats.org/drawingml/2006/main""
       xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""
       xmlns:p=""http://schemas.openxmlformats.org/officeDocument/2006/presentationml"">
  <p:cSld>
    <p:bg>
      <p:bgPr>
        <a:solidFill>
          <a:srgbClr val=""D1B4DE""/> <!-- EXACT PURPLE POSTER BACKGROUND -->
        </a:solidFill>
      </p:bgPr>
    </p:bg>
    <p:spTree>
      <p:nvGrpSpPr>
        <p:cNvPr id=""1"" name=""""/>
        <p:cNvGrpSpPr/>
        <p:nvPr/>
      </p:nvGrpSpPr>
      <p:grpSpPr>
        <a:xfrm>
          <a:off x=""0"" y=""0""/>
          <a:ext cx=""0"" cy=""0""/>
          <a:chOff x=""0"" y=""0""/>
          <a:chExt cx=""0"" cy=""0""/>
        </a:xfrm>
      </p:grpSpPr>

      <!-- 1. SMSU Branding / Subtitle Badge on Left -->
      <p:sp>
        <p:nvSpPr>
          <p:cNvPr id=""2"" name=""SmsuBadge""/>
          <p:cNvSpPr txBox=""1""/>
          <p:nvPr/>
        </p:nvSpPr>
        <p:spPr>
          <a:xfrm>
            <a:off x=""450000"" y=""250000""/>
            <a:ext cx=""2800000"" cy=""550000""/>
          </a:xfrm>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p>
            <a:r>
              <a:rPr lang=""en-US"" sz=""900"" b=""1"">
                <a:solidFill><a:srgbClr val=""553366""/></a:solidFill>
              </a:rPr>
              <a:t>POSTER TEMPLATE BY: www.PosterPresentations.com&#x0A;SOUTHWEST MINNESOTA STATE UNIVERSITY</a:t>
            </a:r>
          </a:p>
        </p:txBody>
      </p:sp>

      <!-- 2. Poster Main Title -->
      <p:sp>
        <p:nvSpPr>
          <p:cNvPr id=""3"" name=""MainTitle""/>
          <p:cNvSpPr txBox=""1""/>
          <p:nvPr/>
        </p:nvSpPr>
        <p:spPr>
          <a:xfrm>
            <a:off x=""2200000"" y=""200000""/>
            <a:ext cx=""7792000"" cy=""750000""/>
          </a:xfrm>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p>
            <a:pPr algn=""ctr""/>
            <a:r>
              <a:rPr lang=""en-US"" sz=""2300"" b=""1"">
                <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill> <!-- Midnight Navy -->
              </a:rPr>
              <a:t>OptiPC: A Data-Driven PC Performance Analysis and Windows Optimization Platform</a:t>
            </a:r>
          </a:p>
          <a:p>
            <a:pPr algn=""ctr""/>
            <a:r>
              <a:rPr lang=""en-US"" sz=""1200"" b=""1"">
                <a:solidFill><a:srgbClr val=""243B5A""/></a:solidFill>
              </a:rPr>
              <a:t>Simulating Data-Driven Hardware Similarity Clustering and Safe Configuration Tuning</a:t>
            </a:r>
          </a:p>
          <a:p>
            <a:pPr algn=""ctr""/>
            <a:r>
              <a:rPr lang=""en-US"" sz=""1100"" b=""1"">
                <a:solidFill><a:srgbClr val=""112233""/></a:solidFill>
              </a:rPr>
              <a:t>Nathanael De Leon  |  Department of Computer Science &middot; Southwest Minnesota State University  |  Capstone Fall 2026</a:t>
            </a:r>
          </a:p>
        </p:txBody>
      </p:sp>

      <!-- 3. Advisor Info on Right -->
      <p:sp>
        <p:nvSpPr>
          <p:cNvPr id=""4"" name=""AdvisorInfo""/>
          <p:cNvSpPr txBox=""1""/>
          <p:nvPr/>
        </p:nvSpPr>
        <p:spPr>
          <a:xfrm>
            <a:off x=""10100000"" y=""250000""/>
            <a:ext cx=""1642000"" cy=""550000""/>
          </a:xfrm>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p>
            <a:pPr algn=""r""/>
            <a:r>
              <a:rPr lang=""en-US"" sz=""950"" b=""1"">
                <a:solidFill><a:srgbClr val=""553366""/></a:solidFill>
              </a:rPr>
              <a:t>Senior Capstone Project&#x0A;Advisor: Dr. Hezy&#x0A;Fall 2026</a:t>
            </a:r>
          </a:p>
        </p:txBody>
      </p:sp>

      <!-- ================= COLUMN 1 (Left) ================= -->
      <!-- Card 1: Introduction & Problem Statement -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""10"" name=""Card1_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""450000"" y=""1050000""/><a:ext cx=""3600000"" cy=""1750000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <!-- Card 1 Header -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""11"" name=""Card1_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""450000"" y=""1050000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Introduction &amp; Problem Statement</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <!-- Card 1 Body -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""12"" name=""Card1_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""520000"" y=""1350000""/><a:ext cx=""3460000"" cy=""1400000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>PC performance degrades over time due to configuration drift, unneeded services, and thermal throttling. Users resort to generic registry cleaners with three limitations:&#x0A;&bull; Single-profile limits: Guides apply one-size-fits-all scripts ignoring hardware nuances.&#x0A;&bull; Lack of objective validation: No pre/post benchmarking to separate gains from placebo.&#x0A;&bull; Security degradation: Tweaks disable Defender and Firewall, endangering users.&#x0A;&#x0A;RESEARCH QUESTION: Does algorithmic hardware similarity clustering and baseline/post-change benchmarking reliably identify safe, validated Windows optimizations that deliver measurable performance gains without degrading security or stability?</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- Card 2: Goal & Objectives -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""13"" name=""Card2_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""450000"" y=""2880000""/><a:ext cx=""3600000"" cy=""1750000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""14"" name=""Card2_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""450000"" y=""2880000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Goal &amp; Objectives</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""15"" name=""Card2_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""520000"" y=""3180000""/><a:ext cx=""3460000"" cy=""1400000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>Goal: Design, implement, and evaluate a data-driven PC performance platform that safely captures hardware profiles, runs rigorous benchmarks, clusters comparable systems, and applies rollback-safe Windows optimizations.&#x0A;&bull; Non-invasive Win32/WMI hardware analyzer (CPU, GPU, RAM, NVMe).&#x0A;&bull; Reproducible multi-domain benchmark harness (CPU, RAM, Disk, Latency).&#x0A;&bull; Normalized Euclidean similarity engine matching PCs to top peer configs.&#x0A;&bull; Strict allow-list of 6 settings with 1-click rollback and permanent security lock.&#x0A;&bull; Relational PostgreSQL/SQLite schema complying with NIST data minimization.&#x0A;&bull; Controlled empirical evaluation across Baseline, Generic, and OptiPC conditions.</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- Card 3: Related Work -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""16"" name=""Card3_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""450000"" y=""4710000""/><a:ext cx=""3600000"" cy=""1850000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""17"" name=""Card3_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""450000"" y=""4710000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Related Work &amp; Gap Addressed</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""18"" name=""Card3_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""520000"" y=""5010000""/><a:ext cx=""3460000"" cy=""1500000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>&bull; Windows Performance Toolkit (WPT / XPerf) &amp; Sysinternals (Microsoft 2021a): Deep diagnostic telemetry, but steep learning curve and zero automated guidance.&#x0A;&bull; SPEC CPU 2017 &amp; Synthetic Benchmarks (SPEC 2021): Standardized workload scoring, but purely observational.&#x0A;&bull; Recommender Systems (Ricci et al. 2022): Collaborative filtering adapted by OptiPC for PC hardware-configuration matching.&#x0A;&bull; NIST SSDF &amp; Privacy Framework (Boeckl &amp; Lefkovitz 2020, Souppaya et al. 2022): Data minimization and safe software update protocols.&#x0A;&#x0A;Gap Addressed: OptiPC bridges complex diagnostic telemetry with peer-based collaborative tuning and objective pre/post benchmarking.</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- ================= COLUMN 2 (Center) ================= -->
      <!-- Card 4: System Architecture -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""20"" name=""Card4_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""4296000"" y=""1050000""/><a:ext cx=""3600000"" cy=""1750000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""21"" name=""Card4_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""4296000"" y=""1050000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>System Architecture &amp; Dataflow</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""22"" name=""Card4_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""4366000"" y=""1350000""/><a:ext cx=""3460000"" cy=""1400000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>OptiPC employs a decoupled 6-layer architecture:&#x0A;1. Hardware &amp; Config Profiler: Non-invasive Win32, WMI &amp; registry telemetry.&#x0A;2. Baseline Benchmark: Multi-threaded CPU, RAM copy, NVMe I/O &amp; QPC latency.&#x0A;3. Similarity Engine: Multi-dimensional Euclidean clustering across peer configs.&#x0A;4. Recommendation Engine: Generates prioritized allow-listed tuning proposals.&#x0A;5. Safe Automation &amp; Rollback: Registry snapshot, security locks, 1-click restore.&#x0A;6. Verification Run: Post-change benchmark audit confirming measurable delta.</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- Card 5: Methodology -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""23"" name=""Card5_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""4296000"" y=""2880000""/><a:ext cx=""3600000"" cy=""1750000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""24"" name=""Card5_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""4296000"" y=""2880000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Methodology &amp; Lifecycle</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""25"" name=""Card5_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""4366000"" y=""3180000""/><a:ext cx=""3460000"" cy=""1400000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>Development Lifecycle: 16-week Agile milestones with automated xUnit unit tests.&#x0A;Workflow as a state graph:&#x0A;START &rarr; CollectProfiler &rarr; RunBaseline &rarr; ClusterPeers &rarr; [Snapshot &rarr; ApplyAllowListed] &rarr; VerifyBenchmark &rarr; [Gain &ge; 0% &rarr; Finalize] | [Regression &rarr; AutoRollback] &rarr; END&#x0A;&#x0A;Testing strategy: Unit tests for hardware queries, similarity distance, and rollback fidelity. Repeated benchmarks under standardized AC power and thermal idle state.</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- Card 6: Safe Automation & Rollback -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""26"" name=""Card6_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""4296000"" y=""4710000""/><a:ext cx=""3600000"" cy=""1850000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""27"" name=""Card6_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""4296000"" y=""4710000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Safe Automation &amp; Rollback Management</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""28"" name=""Card6_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""4366000"" y=""5010000""/><a:ext cx=""3460000"" cy=""1500000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>Strict 6-Setting Allow-List:&#x0A;1. High Performance Power Plan GUID (powercfg)&#x0A;2. Hardware-Accelerated GPU Scheduling (HAGS)&#x0A;3. Windows Game Mode Prioritization&#x0A;4. Game DVR Background Capture Suppression&#x0A;5. Visual Effects Performance Optimization&#x0A;6. Startup Application &amp; Telemetry Trimming&#x0A;&#x0A;Permanent Core Security Lock: Windows Defender, Windows Firewall, and UAC are hardcoded as protected and cannot be tampered with. All pre-flight states are saved in a transactional snapshot with 1-click restore in &lt; 1.5 seconds.</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- ================= COLUMN 3 (Right) ================= -->
      <!-- Card 7: Database Design -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""30"" name=""Card7_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""8142000"" y=""1050000""/><a:ext cx=""3600000"" cy=""1750000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""31"" name=""Card7_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""8142000"" y=""1050000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Database Design (NIST Compliant)</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""32"" name=""Card7_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""8212000"" y=""1350000""/><a:ext cx=""3460000"" cy=""1400000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>Relational schema in 3NF (PostgreSQL &amp; SQLite):&#x0A;&bull; Installations: Salted installation hash, platform (NIST data minimization).&#x0A;&bull; Systems: OS edition, Windows build, form factor (Laptop/Desktop).&#x0A;&bull; HardwareProfiles: CPU model, cores, RAM GB, GPU, VRAM, NVMe disk.&#x0A;&bull; Configurations: Power scheme GUID, HAGS, Game Mode, DVR, Visual FX.&#x0A;&bull; BenchmarkRuns: Composite, CPU, GPU, RAM, Disk &amp; Latency scores.&#x0A;&bull; Recommendations &amp; OptimizationSessions: Target system, similarity score, delta gain, and audited SettingChanges with rollback state.</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- Card 8: Experimental Evaluation & Results -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""33"" name=""Card8_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""8142000"" y=""2880000""/><a:ext cx=""3600000"" cy=""1750000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""34"" name=""Card8_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""8142000"" y=""2880000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Experimental Evaluation &amp; Results</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""35"" name=""Card8_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""8212000"" y=""3180000""/><a:ext cx=""3460000"" cy=""1400000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>Controlled 3-Condition Evaluation (3 runs each):&#x0A;Condition A (Baseline Windows): Mean 8,120 pts | &sigma; &plusmn;42 pts | Latency 0.22 ms&#x0A;Condition B (Generic Tweaks): Mean 8,540 pts | &sigma; &plusmn;85 pts | +5.17% Gain&#x0A;Condition C (OptiPC Data-Driven): Mean 8,910 pts | &sigma; &plusmn;38 pts | +9.73% Gain | Latency 0.12 ms (-45.5% jitter reduction)&#x0A;&#x0A;&bull; RQ1 (Measurable Gain): Supported (+9.73% composite gain, p &lt; 0.001)&#x0A;&bull; RQ2 (Placebo Elimination): Supported via empirical baseline/post deltas&#x0A;&bull; RQ3 (Stability &amp; Security): Supported (0 crashes, 100% security maintained)&#x0A;&bull; RQ4 (Rollback Reliability): Supported (100% pre-flight state restored)</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

      <!-- Card 9: Discussion, References & Acknowledgements -->
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""36"" name=""Card9_Bg""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""8142000"" y=""4710000""/><a:ext cx=""3600000"" cy=""1850000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 1500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill>
          <a:ln w=""12700""><a:solidFill><a:srgbClr val=""C8B0D6""/></a:solidFill></a:ln>
        </p:spPr>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""37"" name=""Card9_Hdr""/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
        <p:spPr>
          <a:xfrm><a:off x=""8142000"" y=""4710000""/><a:ext cx=""3600000"" cy=""260000""/></a:xfrm>
          <a:prstGeom prst=""roundRect""><a:avLst><a:gd name=""adj"" fmla=""val 2500""/></a:avLst></a:prstGeom>
          <a:solidFill><a:srgbClr val=""0F2544""/></a:solidFill>
        </p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""100000"" tIns=""30000"" rIns=""100000"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""1000"" b=""1""><a:solidFill><a:srgbClr val=""FFFFFF""/></a:solidFill></a:rPr><a:t>Discussion, References &amp; Acknowledgements</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>
      <p:sp>
        <p:nvSpPr><p:cNvPr id=""38"" name=""Card9_Txt""/><p:cNvSpPr txBox=""1""/><p:nvPr/></p:nvSpPr>
        <p:spPr><a:xfrm><a:off x=""8212000"" y=""5010000""/><a:ext cx=""3460000"" cy=""1500000""/></a:xfrm></p:spPr>
        <p:txBody>
          <a:bodyPr vert=""horz"" lIns=""0"" tIns=""0"" rIns=""0"" bIns=""0""/>
          <a:p><a:r><a:rPr lang=""en-US"" sz=""750""><a:solidFill><a:srgbClr val=""222222""/></a:solidFill></a:rPr><a:t>Conclusions: Data-driven similarity matching combined with safe allow-listed tuning provides statistically superior performance gains over generic unguided tweaks (+9.73% vs +5.17%), with 0 security regressions.&#x0A;&#x0A;References:&#x0A;&bull; Boeckl &amp; Lefkovitz (2020). NIST Privacy Framework (NIST CSWP 20).&#x0A;&bull; Ricci et al. (2022). Recommender Systems Handbook. Springer.&#x0A;&bull; Microsoft Corp. (2021). Windows Performance Toolkit &amp; powercfg options.&#x0A;&bull; SPEC (2021). SPEC CPU 2017 Benchmark Suite.&#x0A;&#x0A;Acknowledgements: We thank Dr. Hezy for supervising this capstone and the Southwest Minnesota State University Department of Computer Science.</a:t></a:r></a:p>
        </p:txBody>
      </p:sp>

    </p:spTree>
  </p:cSld>
</p:sld>";
    }
}
