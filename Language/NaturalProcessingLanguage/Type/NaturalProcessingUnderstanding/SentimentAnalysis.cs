namespace Language.NaturalProcessingLanguage.Type.NaturalProcessingUnderstanding
{
    class SentimentAnalysis
    {
        //The main types of algorithms used include:

        //1.Rule-based systems, perform SA based on a set of manually crafted rules.
        //  uses a set of human-crafted rules to help identify subjectivity, polarity, or the subject of an opinion:
        //  1.1.Stemming,
        //  1.2.tokenization,
        //  1.3.part-of-speech tagging
        //  1.4.parsing.
        //  1.2.Lexicons (i.e.lists of words and expressions).
        //  1.3.Example of how a rule-based system works:

        //  Defines two lists of polarized words
        //   - negative words such as bad, worst, ugly, etc
        //   - positive words such as good, best, beautiful, etc).
        //  Counts the number of positive and negative words that appear in a given text.
        //  If the number of positive word appearances is greater than the number of negative word appearances, the system returns a positive sentiment, and vice versa.If the numbers are even, the system will return a neutral sentiment.
        //  Rule-based systems are very naive since they don't take into account how words are combined in a sequence. Of course, more advanced processing techniques can be used, and new rules added to support new expressions and vocabulary. However, adding new rules may affect previous results, and the whole system can get very complex. Since rule-based systems often require fine-tuning and maintenance, they’ll also need regular investments.

        //2.Automatic systems, rely on ML techniques to learn from data.

        //3.Hybrid systems that combine both rule-based and automatic approaches.
        //Hybrid systems combine the desirable elements of rule-based and automatic techniques into one system.One huge benefit of these systems is that results are often more accurate.


        //Automatic Approaches
        //Automatic methods using ML classifier:
        //The Training and Prediction Processes
        //In the training process(a),
        //our model learns to associate a particular input(i.e.a text) to the corresponding output(tag) based on the test samples used for training.The feature extractor transfers the text input into a feature vector.Pairs of feature vectors and tags(e.g.positive, negative, or neutral) are fed into the machine learning algorithm to generate a model.
        //In the prediction process(b),
        //the feature extractor is used to transform unseen text inputs into feature vectors.
        //These feature vectors are then fed into the model, which generates predicted tags(again, positive, negative, or neutral).

        //Feature Extraction from Text
        //First step in ML text classifier is to transform the text extraction or text vectorization:
        //-classical bag-of-words or bag-of-ngrams with their frequency.
        //-recently, word embeddings(word vectors):
        // makes it possible for words with similar meaning to have a similar representation,
        // which can improve the performance of classifiers.

        //Classification Algorithms
        //The classification step usually involves a statistical model like:
        //Naïve Bayes: a family of probabilistic algorithms that uses Bayes’s Theorem to predict the category of a text.
        //Logistic Regression,
        //Linear Regression: a very well-known algorithm in statistics used to predict some value(Y) given a set of features(X).
        //Support Vector Machines: a non-probabilistic model which uses a representation of text examples as points in a multidimensional space.Examples of different categories(sentiments) are mapped to distinct regions within that space.Then, new texts are assigned a category based on similarities with existing texts and the regions they’re mapped to.
        //Neural Networks:
        //Deep Learning: a diverse set of algorithms that attempt to mimic the human brain, by employing artificial neural networks to process data.

    }
}
