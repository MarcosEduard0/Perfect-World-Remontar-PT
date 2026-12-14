"""Regras do plano antes de operações reais; nenhum processo é aberto."""
import json
from pathlib import Path
import sys
import unittest

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'ferramentas'))
from testar_remontagem_tres import build_plan


class PlanTests(unittest.TestCase):
    def setUp(self):
        self.rows = json.loads((ROOT/'evidencias/dinamica/pt-inicial-tres-03.json').read_text(encoding='utf-8'))['processes']

    def test_original_members_remain_in_invites_after_one_is_kicked(self):
        plan = build_plan(self.rows)
        self.assertEqual(plan['source_id'],382720)
        self.assertEqual(plan['partner_id'],718128)
        self.assertEqual(plan['kick_ids'],[667936])
        self.assertEqual(set(plan['invite_ids']),{667936,718128})

    def test_self_at_end_still_selects_a_different_partner(self):
        for row in self.rows:
            row['members'] = [m for m in row['members'] if m['id']!=382720]+[m for m in row['members'] if m['id']==382720]
        plan = build_plan(self.rows)
        self.assertNotEqual(plan['partner_id'],plan['source_id'])
        self.assertEqual(len(plan['kick_ids']),1)

    def test_duplicate_ids_rejected(self):
        self.rows[0]['members'][2]['id'] = 667936
        with self.assertRaises(ValueError): build_plan(self.rows)

    def test_disagreeing_leader_rejected(self):
        self.rows[1]['leader_id'] = 718128
        with self.assertRaises(ValueError): build_plan(self.rows)

    def test_incomplete_snapshot_rejected(self):
        self.rows[0]['stable_on_recheck'] = False
        with self.assertRaises(ValueError): build_plan(self.rows)

    def test_observer_not_in_party_rejected(self):
        self.rows[2]['player_id'] = 999999
        with self.assertRaises(ValueError): build_plan(self.rows)


if __name__ == '__main__':
    unittest.main()
