from sklearn.datasets import make_blobs
N_FEATURE = 5
data = make_blobs(
    n_samples=2,
    n_features=5,
    centers=2,
    cluster_std=1.0,
    center_box=(-5.0, 5.0),
    shuffle=True,
    random_state=11,
)