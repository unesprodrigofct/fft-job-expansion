"""Structural checks for the currently configured Mod Studio job assets."""

import json
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1] / "LegendaryJobs" / "ModStudioJobs"
JOBS = {
    "assassin",
    "divine-knight",
    "fallen-knight",
    "holy-knight",
    "skyseer",
}
NEEDS = {
    "assassin": [(83, 8), (89, 8)],
    "divine-knight": [(76, 8), (86, 8)],
    "fallen-knight": [(76, 8), (80, 8)],
    "holy-knight": [(76, 8), (79, 8)],
    "skyseer": [(81, 8), (85, 8)],
}


class JobAssetTests(unittest.TestCase):
    def test_current_job_set_and_unlocks(self):
        actual = {p.parent.name for p in ROOT.glob("*/job.json")}
        self.assertEqual(JOBS, actual)
        for job in sorted(JOBS):
            with self.subTest(job=job):
                data = json.loads((ROOT / job / "job.json").read_text(encoding="utf-8-sig"))
                expected = [{"Job": number, "Level": level} for number, level in NEEDS[job]]
                self.assertEqual(expected, data["Needs"])
                record = data["Record"]
                self.assertEqual(49, len(record))
                self.assertTrue(all(isinstance(value, int) and 0 <= value <= 255 for value in record))

    def test_fell_knight_display_name(self):
        data = json.loads((ROOT / "fallen-knight" / "job.json").read_text(encoding="utf-8-sig"))
        definition = json.loads(
            (ROOT.parent / "JobDefinitions" / "fallen-knight.json").read_text(encoding="utf-8-sig")
        )
        self.assertEqual("Fell Knight", data["Name"])
        self.assertEqual("Fell Knight", data["Words"]["Name"])
        self.assertEqual("Fell Knight", definition["displayName"])
        self.assertEqual(
            ["fft_job_expansion_fell_knight_original_balmafula_uitx"],
            data["Look"]["Portraits"]["Woman"],
        )
        portrait_root = ROOT.parent / "FFTIVC" / "data" / "enhanced" / "ui" / "ffto" / "common" / "face"
        self.assertTrue(
            (portrait_root / "texture" / "fft_job_expansion_fell_knight_original_balmafula_uitx.tex").is_file()
        )
        self.assertTrue(
            (portrait_root / "textureparts" / "fft_job_expansion_fell_knight_original_balmafula_uitx.utexpt").is_file()
        )

    def test_texture_files_and_palette_structure(self):
        for job in sorted(JOBS):
            data = json.loads((ROOT / job / "job.json").read_text(encoding="utf-8-sig"))
            for who in ("Man", "Woman"):
                with self.subTest(job=job, who=who):
                    textures = data["Look"]["Textures"][who]
                    self.assertEqual(2, len(textures))
                    self.assertEqual(131072, (ROOT / job / textures[0]).stat().st_size)
                    self.assertEqual(118784, (ROOT / job / textures[1]).stat().st_size)
                    palettes = data["Look"]["Colors"][who]
                    self.assertGreaterEqual(len(palettes), 1)
                    self.assertTrue(all(len(palette) == 16 for palette in palettes))

    def test_job_portrait_assets_exist(self):
        portrait_root = ROOT.parent / "FFTIVC" / "data" / "enhanced" / "ui" / "ffto" / "common" / "face"
        references = 0
        for job in sorted(JOBS):
            data = json.loads((ROOT / job / "job.json").read_text(encoding="utf-8-sig"))
            for sex, names in data["Look"]["Portraits"].items():
                for name in names:
                    with self.subTest(job=job, sex=sex, portrait=name):
                        self.assertTrue((portrait_root / "texture" / f"{name}.tex").is_file())
                        self.assertTrue((portrait_root / "textureparts" / f"{name}.utexpt").is_file())
                        references += 1
        self.assertEqual(10, references)

    def test_assassin_uses_original_dancer_portrait_for_celia(self):
        job = json.loads((ROOT / "assassin" / "job.json").read_text(encoding="utf-8-sig"))
        portrait = "fft_job_expansion_assassin_original_dancer_uitx"
        self.assertEqual([portrait], job["Look"]["Portraits"]["Woman"])
        portrait_root = ROOT.parent / "FFTIVC" / "data" / "enhanced" / "ui" / "ffto" / "common" / "face"
        self.assertTrue((portrait_root / "texture" / f"{portrait}.tex").is_file())
        self.assertTrue((portrait_root / "textureparts" / f"{portrait}.utexpt").is_file())
        self.assertTrue((ROOT.parents[1] / "assets" / "portraits" / "assassin-celia-original-dancer.png").is_file())

    def test_assassin_hair_colors_stay_warm(self):
        job = json.loads((ROOT / "assassin" / "job.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(["#885818", "#A07028", "#E8B040"], job["Look"]["Colors"]["Man"][0][10:13])
        self.assertEqual(["#684828", "#C87020", "#E0A038"], job["Look"]["Colors"]["Woman"][0][10:13])

    def test_skyseer_female_palette_is_gray_with_blue_accents(self):
        job = json.loads((ROOT / "skyseer" / "job.json").read_text(encoding="utf-8-sig"))
        palette = job["Look"]["Colors"]["Woman"][0]
        self.assertEqual(["#A8ADB3", "#315E8C", "#505860", "#818991", "#C3C7CC"], palette[2:7])
        self.assertEqual(["#20395A", "#416C9B", "#81A7CE"], palette[7:10])

    def test_assassin_custom_abilities_have_jp_costs(self):
        root = ROOT.parent / "ModStudioAbilities"
        expected = {
            "Petrify": (181, 100),
            "Shadowbind": (182, 200),
            "Suffocate": (183, 300),
            "Ultima": (154, 400),
            "Charm": (201, 500),
        }
        job = json.loads((ROOT / "assassin" / "job.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(list(expected), job["Skillset"]["Actions"])
        for name, (source_id, cost) in expected.items():
            with self.subTest(ability=name):
                data = json.loads((root / name.lower() / "ability.json").read_text(encoding="utf-8-sig"))
                self.assertEqual("Mod Studio ability", data["Format"])
                self.assertEqual(name, data["Name"])
                self.assertEqual(source_id, data["Like"])
                self.assertEqual(8, len(data["Record"]))
                self.assertEqual([cost & 0xFF, cost >> 8], data["Record"][:2])
                self.assertEqual(14, len(data["Action"]))


if __name__ == "__main__":
    unittest.main()
