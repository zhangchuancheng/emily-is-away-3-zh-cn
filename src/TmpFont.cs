using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

// For the original TextMesh Pro 1.0.56 runtime. Existing Latin glyphs, button
// sprites, markup and per-control materials are kept in the game's primary font.
public static class TmpFont
{
    private static TMP_FontAsset[] pages;
    private static bool failed;

    public static void Ensure(TMP_Text text, string folder)
    {
        if (failed || text == null) return;
        TMP_FontAsset parent = text.font;
        if (parent == null || parent.material == null) return;
        try
        {
            if (pages == null || pages[0] == null)
            {
                string dir = Path.Combine(folder, "fonts");
                List<TMP_FontAsset> loaded = new List<TMP_FontAsset>();
                for (int i = 0; ; ++i)
                {
                    string path = Path.Combine(dir, "han-" + i.ToString("00") + ".sdf");
                    if (i != 0 && !File.Exists(path)) break;
                    loaded.Add(Load(path, parent.material));
                }
                pages = loaded.ToArray();
            }
            var defaults = TMP_Settings.fallbackFontAssets;
            if (defaults != null)
                foreach (TMP_FontAsset page in pages)
                    if (!defaults.Contains(page)) defaults.Add(page);
            if (parent.fontWeights != null)
                foreach (var weight in parent.fontWeights)
                {
                    Attach(weight.regularTypeface);
                    Attach(weight.italicTypeface);
                }
            Attach(parent);
        }
        catch (Exception ex)
        {
            failed = true;
            Debug.LogError("[EmilyZH] Chinese font initialization failed: " + ex);
        }
    }

    private static void Attach(TMP_FontAsset parent)
    {
        if (parent == null) return;
        if (parent.fallbackFontAssets == null)
                parent.fallbackFontAssets = new List<TMP_FontAsset>();
            foreach (TMP_FontAsset page in pages)
                if (parent != page && !parent.fallbackFontAssets.Contains(page))
                    parent.fallbackFontAssets.Add(page);
    }

    private static TMP_FontAsset Load(string path, Material original)
    {
        int dim, em, pad;
        TMP_Glyph[] glyphs;
        byte[] pixels;
        using (BinaryReader input = new BinaryReader(File.OpenRead(path)))
        {
            if (input.ReadUInt32() != 0x3130485A) throw new IOException(path);
            dim = input.ReadUInt16();
            em = input.ReadUInt16();
            pad = input.ReadUInt16();
            glyphs = new TMP_Glyph[input.ReadUInt16()];
            if (dim > 4096 || em < 1 || glyphs.Length == 0 ||
                input.BaseStream.Length != 12 + glyphs.Length * 16 + dim * dim)
                throw new IOException(path);
            for (int i = 0; i < glyphs.Length; ++i)
            {
                TMP_Glyph g = new TMP_Glyph();
                g.id = input.ReadUInt16();
                g.x = input.ReadUInt16();
                g.y = input.ReadUInt16();
                g.width = input.ReadUInt16();
                g.height = input.ReadUInt16();
                g.xOffset = input.ReadInt16();
                g.yOffset = input.ReadInt16();
                g.xAdvance = input.ReadUInt16() / 64f;
                g.scale = 1f;
                glyphs[i] = g;
            }
            pixels = input.ReadBytes(dim * dim);
        }
        // Keep the CPU copy only while uploading to the GPU in the 32-bit player.
        string name = "Emily-" + Path.GetFileNameWithoutExtension(path);
        Texture2D atlas = new Texture2D(dim, dim, TextureFormat.Alpha8, false, true);
        atlas.name = name + " Atlas";
        atlas.hideFlags = HideFlags.HideAndDontSave;
        atlas.wrapMode = TextureWrapMode.Clamp;
        atlas.filterMode = FilterMode.Bilinear;
        atlas.LoadRawTextureData(pixels);
        atlas.Apply(false, true);
        Material material = new Material(original);
        material.name = name + " Material";
        material.hideFlags = HideFlags.HideAndDontSave;
        material.mainTexture = atlas;
        if (material.HasProperty("_GradientScale"))
        {
            material.SetFloat("_GradientScale", pad + 1);
            material.SetFloat("_TextureWidth", dim);
            material.SetFloat("_TextureHeight", dim);
            material.SetFloat("_WeightNormal", 0f);
            material.SetFloat("_WeightBold", 0.55f);
        }

        TMP_FontAsset font = ScriptableObject.CreateInstance<TMP_FontAsset>();
        font.name = name;
        font.hideFlags = HideFlags.HideAndDontSave;
        font.fontAssetType = TMP_FontAsset.FontAssetTypes.SDF;
        font.atlas = atlas;
        font.material = material;
        font.boldStyle = 0.55f;
        font.boldSpacing = 0f;
        font.fallbackFontAssets = new List<TMP_FontAsset>();
        FaceInfo face = new FaceInfo();
        face.Name = name;
        face.PointSize = em;
        face.Scale = 1f;
        face.LineHeight = em * 1.12f;
        face.Ascender = em * 0.88f;
        face.CapHeight = em * 0.74f;
        face.Descender = -em * 0.20f;
        face.CenterLine = em * 0.34f;
        face.Underline = -em * 0.12f;
        face.UnderlineThickness = em * 0.05f;
        face.strikethrough = em * 0.34f;
        face.strikethroughThickness = face.UnderlineThickness;
        face.SubSize = 0.6f;
        face.SuperscriptOffset = em * 0.4f;
        face.SubscriptOffset = -em * 0.2f;
        face.TabWidth = em * 2f;
        face.Padding = pad;
        face.AtlasWidth = face.AtlasHeight = dim;
        font.AddFaceInfo(face);
        font.AddGlyphInfo(glyphs);
        font.AddKerningInfo(new KerningTable());
        font.ReadFontDefinition();
        Debug.Log("[EmilyZH] " + name + ": " + glyphs.Length + " glyphs, shader " + material.shader.name);
        return font;
    }
}
