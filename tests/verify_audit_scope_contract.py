import json, pathlib, re, unittest
ROOT = pathlib.Path(__file__).resolve().parents[1]

class AuditScopeContract(unittest.TestCase):
    def test_each_read_has_an_independent_scope(self):
        source = (ROOT / "src/Dhole.AuditLogs.Api/Endpoints/AuditEventEndpoints.cs").read_text()
        names = (ROOT / "src/Dhole.AuditLogs.Api/Authorization/AuditLogsScopeNames.cs").read_text()
        contract = json.loads((ROOT / "docs/security/audit-scope-contract.json").read_text())
        constants = dict(re.findall(r'const string (\w+) = "([^"]+)";', names))
        routes = list(re.finditer(r'\.MapGet\(\s*"([^"]+)"', source))
        actual = []
        for i, route in enumerate(routes):
            segment = source[route.start():routes[i+1].start() if i+1 < len(routes) else len(source)]
            policies = [constants[p] for p in re.findall(r'\.RequireScope\(AuditLogsScopeNames\.(\w+)\)', segment)]
            self.assertTrue(policies)
            actual.append((route[1], policies[0], policies[1:]))
        self.assertEqual(actual, [(e["relativeRoute"], e["scope"], e["additionalPrerequisites"]) for e in contract["endpoints"]])
        self.assertEqual(len(actual), len({a[1] for a in actual}))
        self.assertIn(".RequireAuthorization()", source[:routes[0].start()])

if __name__ == "__main__":
    unittest.main()
