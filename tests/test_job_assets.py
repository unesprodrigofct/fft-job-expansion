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
    "skyseer": [(79, 8), (81, 8), (85, 8)],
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


if __name__ == "__main__":
    unittest.main()
