package ir.kardanesh.gradecalculator

import android.app.Activity
import android.os.Bundle
import android.graphics.Typeface
import android.view.Gravity
import android.view.View
import android.view.inputmethod.InputMethodManager
import android.content.Context
import android.text.InputType
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.TextView
import java.util.Locale

class MainActivity : Activity() {
    private lateinit var writtenInput: EditText
    private lateinit var practicalInput: EditText
    private lateinit var resultText: TextView

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        window.statusBarColor = android.graphics.Color.rgb(18, 54, 91)
        window.navigationBarColor = android.graphics.Color.rgb(18, 54, 91)
        window.decorView.layoutDirection = View.LAYOUT_DIRECTION_RTL
        setContentView(createScreen())
    }

    private fun createScreen(): View {
        val navy = android.graphics.Color.rgb(18, 54, 91)
        val blue = android.graphics.Color.rgb(35, 105, 165)
        val page = ScrollView(this).apply {
            setBackgroundColor(android.graphics.Color.rgb(245, 248, 252))
            isFillViewport = true
        }
        val content = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            gravity = Gravity.CENTER
            setPadding(dp(24), dp(28), dp(24), dp(28))
            layoutDirection = View.LAYOUT_DIRECTION_RTL
        }
        content.addView(TextView(this).apply {
            text = getString(R.string.app_name)
            textSize = 23f
            setTextColor(navy)
            typeface = Typeface.DEFAULT_BOLD
            gravity = Gravity.CENTER
        }, centeredParams(bottom = 10))
        content.addView(TextView(this).apply {
            text = "نمره‌های کتبی و عملی را وارد کنید"
            textSize = 15f
            setTextColor(android.graphics.Color.DKGRAY)
            gravity = Gravity.CENTER
        }, centeredParams(bottom = 28))
        content.addView(label("نمره کتبی (۰ تا ۱۰۰)"), centeredParams(bottom = 8))
        writtenInput = gradeField("مثلاً ۷۵")
        content.addView(writtenInput, fieldParams(bottom = 18))
        content.addView(label("نمره عملی (۰ تا ۱۰۰)"), centeredParams(bottom = 8))
        practicalInput = gradeField("مثلاً ۸۵")
        content.addView(practicalInput, fieldParams(bottom = 24))
        content.addView(Button(this).apply {
            text = "محاسبه نمره"
            textSize = 17f
            isAllCaps = false
            setTextColor(android.graphics.Color.WHITE)
            setBackgroundColor(blue)
            setOnClickListener { calculateGrade() }
        }, fieldParams(height = 52, bottom = 18))
        resultText = TextView(this).apply {
            text = "نتیجه محاسبه اینجا نمایش داده می‌شود"
            textSize = 17f
            setTextColor(navy)
            typeface = Typeface.DEFAULT_BOLD
            gravity = Gravity.CENTER
            setPadding(dp(8), dp(12), dp(8), dp(12))
        }
        content.addView(resultText, centeredParams(bottom = 24))
        content.addView(TextView(this).apply {
            text = "produce by aliakbar ahmadi"
            textSize = 12f
            setTextColor(android.graphics.Color.rgb(120, 130, 145))
            gravity = Gravity.CENTER
        }, centeredParams())
        page.addView(content)
        return page
    }

    private fun label(value: String) = TextView(this).apply {
        text = value
        textSize = 16f
        setTextColor(android.graphics.Color.rgb(45, 55, 70))
        gravity = Gravity.CENTER
    }

    private fun gradeField(hintText: String) = EditText(this).apply {
        hint = hintText
        textSize = 18f
        gravity = Gravity.CENTER
        textAlignment = View.TEXT_ALIGNMENT_CENTER
        inputType = InputType.TYPE_CLASS_NUMBER or InputType.TYPE_NUMBER_FLAG_DECIMAL
        setSingleLine(true)
        setPadding(dp(12), dp(10), dp(12), dp(10))
        layoutDirection = View.LAYOUT_DIRECTION_LTR
    }

    private fun calculateGrade() {
        val written = parseGrade(writtenInput.text.toString())
        val practical = parseGrade(practicalInput.text.toString())
        if (written == null || practical == null || written !in 0.0..100.0 || practical !in 0.0..100.0) {
            resultText.text = "لطفاً هر دو نمره را بین ۰ تا ۱۰۰ وارد کنید."
            resultText.setTextColor(android.graphics.Color.rgb(180, 55, 45))
            return
        }
        val finalGrade = (written * 0.25 + practical * 0.75) / 5.0
        val passed = finalGrade >= 14.0 && written >= 50.0 && practical >= 70.0
        resultText.text = if (passed) {
            "نمره نهایی: ${String.format(Locale.US, "%.2f", finalGrade)}\nوضعیت: قبول"
        } else {
            "کد مردودی: ۹۲"
        }
        resultText.setTextColor(if (passed) android.graphics.Color.rgb(30, 125, 75) else android.graphics.Color.rgb(180, 55, 45))
        writtenInput.text.clear()
        practicalInput.text.clear()
        val manager = getSystemService(Context.INPUT_METHOD_SERVICE) as InputMethodManager
        manager.hideSoftInputFromWindow(practicalInput.windowToken, 0)
        writtenInput.clearFocus()
        practicalInput.clearFocus()
    }

    private fun parseGrade(raw: String): Double? {
        val normalized = raw.trim()
            .replace('۰', '0').replace('۱', '1').replace('۲', '2')
            .replace('۳', '3').replace('۴', '4').replace('۵', '5')
            .replace('۶', '6').replace('۷', '7').replace('۸', '8').replace('۹', '9')
            .replace('٠', '0').replace('١', '1').replace('٢', '2')
            .replace('٣', '3').replace('٤', '4').replace('٥', '5')
            .replace('٦', '6').replace('٧', '7').replace('٨', '8').replace('٩', '9')
            .replace(',', '.')
        return normalized.toDoubleOrNull()
    }

    private fun centeredParams(bottom: Int = 0) = LinearLayout.LayoutParams(
        LinearLayout.LayoutParams.MATCH_PARENT, LinearLayout.LayoutParams.WRAP_CONTENT
    ).apply { bottomMargin = dp(bottom) }

    private fun fieldParams(height: Int = 54, bottom: Int = 0) = LinearLayout.LayoutParams(
        dp(270), dp(height)
    ).apply {
        gravity = Gravity.CENTER_HORIZONTAL
        bottomMargin = dp(bottom)
    }

    private fun dp(value: Int): Int = (value * resources.displayMetrics.density).toInt()
}