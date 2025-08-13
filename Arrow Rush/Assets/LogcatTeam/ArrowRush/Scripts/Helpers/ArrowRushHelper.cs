using UnityEngine;
using UnityEngine.EventSystems;
#if USE_SPINE
using Spine.Unity;
#endif
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Logcat.ArrowRush
{
    public class ArrowRushHelper
    {
        #region Math
        public static float SmoothStep(float t)
        {
            t = Mathf.Clamp(t, 0.0f, 1.0f);
            return t * t * t * (t * (t * 6.0f - 15.0f) + 10.0f);
        }

        public static float StepToDesiredValue(float fCurr, float fDesired, float fMaxStep)
        {
            float fDelta = fDesired - fCurr;
            if (fDelta < -fMaxStep)
                fDelta = -fMaxStep;
            else if (fDelta > fMaxStep)
                fDelta = fMaxStep;

            return fDelta;
        }

        public static Vector3 StepToDesiredVector3(Vector3 vCurr, Vector3 vDesired, float fMaxStep)
        {
            Vector3 vTot = vDesired - vCurr;
            float fLen = vTot.magnitude;
            vTot.Normalize();
            if (fLen <= Mathf.Epsilon)
                return Vector3.zero;

            if (fLen > fMaxStep)
                fLen = fMaxStep;
            return vTot * fLen;
        }

        public static Color StepToDesiredColor(Color cCurr, Color cDesired, float fMaxStep)
        {
            Color cTot = cDesired - cCurr;
            float fLen = Mathf.Sqrt(cTot.r * cTot.r + cTot.g * cTot.g + cTot.b * cTot.b + cTot.a * cTot.a);

            if (fLen < Mathf.Epsilon)
                return new Color(0, 0, 0, 0);

            if (fLen > fMaxStep)
                cTot = cTot * (fMaxStep / fLen);

            return cTot;
        }


        public static float ScaleEffect(float timer, float scaleAmp = 0.2f)
        {
            if (timer < 0.0f)
                return 0.0f;

            float outScale = 1.0f;
            float delta;
            delta = 1.0f - timer * 20.0f * 0.15f;
            if (delta < 0.0f)
                delta = 0.0f;
            delta = 1.0f - scaleAmp * delta * Mathf.Sin((1.0f - delta * 0.5f) * MathF.PI * 5.5f);
            outScale *= delta;

            return outScale;
        }
        #endregion Math

        public static T FindChildRecursive<T>(GameObject obj, string name)
        {
            foreach (Transform o in obj.transform)
            {
                if (o.name == name && o.gameObject.GetComponent<T>() != null)
                    return o.gameObject.GetComponent<T>();
                T res = FindChildRecursive<T>(o.gameObject, name);
                if (res != null)
                    return res;
            }
            return default(T);
        }

        public static bool IsOnline()
        {
            return Application.internetReachability != NetworkReachability.NotReachable;
        }

        public static float GetAngle(Vector3 fromPos, Vector3 toPos, Vector3 forwardDir)
        {
            Vector3 vDir = toPos - fromPos;
            Vector3 vRight = Quaternion.Euler(0.0f, 0.0f, -90.0f) * forwardDir;
            vDir.Normalize();
            float fDot = Vector3.Dot(vDir, forwardDir);
            fDot = Mathf.Acos(fDot);
            if (Vector3.Dot(vDir, vRight) > 0.0f)
                fDot *= -1.0f;
            return fDot * Mathf.Rad2Deg;
        }

        public static float GetAngle(Vector3 vDir, Vector3 forwardDir)
        {
            Vector3 vRight = Quaternion.Euler(0.0f, 0.0f, -90.0f) * forwardDir;
            vDir.Normalize();
            float fDot = Vector3.Dot(vDir, forwardDir);
            fDot = Mathf.Acos(fDot);
            if (Vector3.Dot(vDir, vRight) > 0.0f)
                fDot *= -1.0f;
            return fDot * Mathf.Rad2Deg;
        }

        public static float GetPositiveAngle(float angle)
        {
            if (angle < 0.0f)
                angle += 360.0f;
            return angle;
        }

        public static float GetNegativeAngle(float angle)
        {
            if (angle > 180.0f)
                angle -= 360.0f;
            return angle;
        }

        public static Vector3 GetNegativeAngle(Vector3 rot)
        {
            rot.x = GetNegativeAngle(rot.x);
            rot.y = GetNegativeAngle(rot.y);
            rot.z = GetNegativeAngle(rot.z);

            return rot;
        }

        public static float GetNormalAngle(float angle)
        {
            if (angle < -180.0f)
                angle = 360.0f + angle;
            else if (angle > 180.0f)
                angle -= 360.0f;
            return angle;
        }

        public static Vector3 GetNormalAngle(Vector3 rot)
        {
            rot.x = GetNormalAngle(rot.x);
            rot.y = GetNormalAngle(rot.y);
            rot.z = GetNormalAngle(rot.z);

            return rot;
        }

        public static bool IsPointerOverUIObject()
        {
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
            return results.Count > 0;
        }

        public static bool IsPointerOverUIObject(string uiName)
        {
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);

            for (int q = 0; q < results.Count; q++)
            {
                if (string.Compare(results[q].gameObject.name, uiName) == 0)
                    return true;
            }

            return false;
        }

        private static Plane _plane = new Plane();
        public static Vector3 GetWorldPos(Vector3 screenPosition, float z)
        {
            screenPosition.z = 0.0f;
            Ray ray = Camera.main.ScreenPointToRay(screenPosition);
            _plane.SetNormalAndPosition(Vector3.forward, new Vector3(0, 0, z));
            float distance = 0.0f;
            _plane.Raycast(ray, out distance);
            return ray.GetPoint(distance);
        }

        private static Plane _plane2 = new Plane();
        private static Vector3 _planeNormal = Vector3.up;
        public static void SetPlaneNormal(Transform tm)
        {
            _planeNormal = tm.up;
        }
        public static Vector3 GetWorldPos2(Vector3 screenPosition, float z)
        {
            screenPosition.z = 0.0f;
            Ray ray = Camera.main.ScreenPointToRay(screenPosition);
            _plane2.SetNormalAndPosition(_planeNormal, _planeNormal.normalized * z);
            float distance = 0.0f;
            _plane2.Raycast(ray, out distance);
            return ray.GetPoint(distance);
        }

        public static Vector3 GetScreenPos(Vector3 wp)
        {
            return Camera.main.WorldToScreenPoint(wp);
        }

        public static Vector3 GetMidScreenPos()
        {
            return new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0.0f);
        }

        public static string HexConverter(Color c)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}{3:X2}", ToByte(c.r), ToByte(c.g), ToByte(c.b), ToByte(c.a));
        }

        private static byte ToByte(float f)
        {
            f = Mathf.Clamp01(f);
            return (byte)(f * 255);
        }

        public static string ColorText(string text, Color c)
        {
            string cs = HexConverter(c);
            return string.Format("<color={0}>{1}</color>", cs, text);
        }

        public static Color ColorWithAlpha(Color c, float alpla)
        {
            c.a = Mathf.Clamp01(alpla);
            return c;
        }
    }
}