#load "../fixtures/focus.csx"
using UnityEngine;

await Focus.Open();
await Focus.Click();
await Focus.Press(KeyCode.Escape);
Focus.Seen("key:cancel");
Focus.StillOpen();
Focus.Close();
