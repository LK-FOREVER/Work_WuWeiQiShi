// // ©2015 - 2023 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.

using System.Collections;
using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace POPBlocks.Scripts
{
    public class CameraHandler : MonoBehaviour
    {
        public Field field;
        [SerializeField] private RectTransform rect;
        public Transform pivot;
        private Vector3 savepos;
        private bool shake;

        private float X;
        private float Y;
        private bool isFrist = false;
        public GameObject uiHe;

        private void Awake()
        {
            if (PlayerPrefs.GetInt("UIhe") == 1)
            {
                uiHe.SetActive(false);
            }
        }
        private void Start()
        {
            isFrist = true;
            transform.position = new Vector3(-1000, transform.position.y, -10);
            StartCoroutine(FindSize());
        }

        IEnumerator FindSize()
        {
            yield return null;
            var camera = GetComponent<Camera>();
            yield return new WaitWhile(() => field.worldRect == Rect.zero);
            var fieldRect = field.worldRect;
            var centerRect = GetWorldRect(rect, rect.lossyScale);
            camera.orthographicSize = 6.3f;
            var rectPosition = (Vector3)((Vector2)rect.position - field.GetCenter());
            var targetPos = camera.transform.position - rectPosition;
            transform.DOMove(targetPos, 0.5f).OnComplete(BeginGame);
        }

        private void BeginGame()
        {
            savepos = transform.position;
            LevelManager.Instance.GameState = GameState.PrepareTutorial;
        }

        public void Shake()
        {
            if (shake) return;
            shake = true;
            transform.DOShakePosition(0.2f, Vector3.one, 10, 180).OnComplete(() =>
            {
                transform.position = savepos;
                shake = false;
            });
        }

        private Rect GetWorldRect(RectTransform rt, Vector2 scale)
        {
            // Convert the rectangle to world corners and grab the top left
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector3 topLeft = corners[0];

            if (isFrist == true)
            {
                isFrist = false;
                //X = LevelManager.Instance.level.size.x;
                //Y = LevelManager.Instance.level.size.y;

                if (GameManager.Instance._mapProgressManager.CurrentLevel > 13)
                {
                    rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 1500.35f);
                    rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 850.79f);
                }
            }
            Vector2 scaledSize = new Vector2(scale.y * rt.rect.size.y, scale.x * rt.rect.size.x);
            return new Rect(topLeft, scaledSize);
        }

        //    private Rect GetWorldRect(RectTransform rt, Vector2 scale)
        //    {
        //        // Convert the rectangle to world corners and grab the top left
        //        Vector3[] corners = new Vector3[4];
        //        rt.GetWorldCorners(corners);
        //        Vector3 topLeft = corners[0];

        //        // Rescale the size appropriately based on the current Canvas scale
        //        Vector2 scaledSize = new Vector2(scale.x * rt.rect.size.x, scale.y * rt.rect.size.y);

        //        return new Rect(topLeft, scaledSize);
        //    }
    }
}